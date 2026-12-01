
using JustTickIt.WebAppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using JustTickIt.WebAppMVC.ServiceAccess;

namespace JustTickIt.WebAppMVC.BusinessLogic
{
    //*
    //logic samler alle API-kald via serviceAccess og mapper api-modelle til viewmodels.
    //logic styrrer hele ordre-flowet i MVC og forbereder data til controller
    //*
    public class OrderFlowLogic
    {
        private readonly ICustomerServiceAccess _customers;
        private readonly IPerformanceServiceAccess _performances;
        private readonly IPerformanceItemServiceAccess _performanceItems;
        private readonly ISeatServiceAccess _seat;
        private readonly IOrderServiceAccess _order;



        public OrderFlowLogic(ICustomerServiceAccess customers, 
            IPerformanceServiceAccess performances, 
            IPerformanceItemServiceAccess performanceItems, 
            ISeatServiceAccess seats, 
            IOrderServiceAccess orders)
        {
            _customers = customers;
            _performances = performances;
            _performanceItems = performanceItems;
            _seat = seats;
            _order = orders;
        }

        public async Task<List<CustomerViewModel>> GetCustomers()
        {
            var customer = await _customers.GetCustomersAsync() ?? new List<CustomerViewModel>(); ;
            var viewmodel = customer.Select(c => new CustomerViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Mail = c.Mail,
                Phone = c.Phone
            }).ToList();
            return viewmodel;
        }
        public async Task<List<PerformanceViewModel>> GetPerformances()
        {
            //hent api igennem serviceAccess
            var performances = await _performances.GetPerformancesAsync();
            //map api-model til viewmodel
            var viewmodel = performances.Select(p => new PerformanceViewModel
            {
                PerformanceId = p.PerformanceId,
                Title = p.Title,
                BasisPrice = p.BasisPrice,
                Description = p.Description,
                ImagePath = $"/images/" + p.Title.Replace(" ", "") + ".jpg"
            }).ToList();
            //returner liste(mapped)
            return viewmodel;
        }

        public async Task<List<PerformanceItemViewModel>> GetItems(int performanceId)
        {
            //Kalder Interfacet "IPerformanceItemServiceAccess.GetPerformanceItemsAsync"
            //som henter alle de performanceItems på det givne performanceId og mapper dem til PerformanceItemViewModel.
            var performanceItems = await _performanceItems.GetPerformanceItemsAsync(performanceId);
            if (performanceItems == null)
                return new List<PerformanceItemViewModel>();
            var viewmodel = performanceItems.Select(pI => new PerformanceItemViewModel
            {
                PerformanceId = pI.PerformanceId,
                Date = pI.Date,
                PerformanceStart = pI.PerformanceStart,
                PerformanceEnd = pI.PerformanceEnd,
                PerformanceItemId = pI.PerformanceItemId,
                StageNo = pI.stageNo

            }).ToList();
            return viewmodel;
        }

        public async Task<CustomerViewModel> GetCustomer(int id)
        {
            //Kalder Interfacet "ICustomerServiceAccess.GetCustomersAsync" og henter den givne Customer ud fra id
            var c = (await _customers.GetCustomersAsync(id)).FirstOrDefault();
            return new CustomerViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Mail = c.Mail,
                Phone = c.Phone
            };
        }

        public async Task<PerformanceViewModel> GetPerformance(int performanceId)
        {
            //Kalder Interfacet "IPerformanceServiceAccess.GetPerformancesAsync" og den enkelte performance til PerformanceViewModel.
            var p = (await _performances.GetPerformancesAsync(performanceId)).FirstOrDefault();
            return new PerformanceViewModel
            {
                PerformanceId = p.PerformanceId,
                Title = p.Title,
                BasisPrice = p.BasisPrice,
                Description = p.Description,
                ImagePath = "/images/" + p.Title.Replace(" ", "") + ".jpg"
            };
        }

        public async Task<PerformanceItemViewModel> GetPerformanceItem(int performanceItemId)
        {
            //Kalder Interfacet "IPerformanceItemServiceAccess.GetPerformanceItemByIdAsync" og mapper  den enkelte performanceitem til PerformanceItemViewModel.
            var pItem = await _performanceItems.GetPerformanceItemByIdAsync(performanceItemId);
            if (pItem == null)
                return null;
            return new PerformanceItemViewModel
            {
                PerformanceId = pItem.PerformanceId,
                Date = pItem.Date,
                PerformanceStart = pItem.PerformanceStart,
                PerformanceEnd = pItem.PerformanceEnd,
                PerformanceItemId = pItem.PerformanceItemId,
                StageNo = pItem.stageNo

            };
        }
        public async Task<List<BaseSeatViewModel>> GetSeatsByIds(List<int> ids)
        {
            //Kalder Interfacet "ISeatServiceAccess.GetSeatsByIdsAsync" og mapper dem til BaseSeatViewModel.
            var s = await _seat.GetSeatsByIdsAsync(ids);
            return s.Select(s => new BaseSeatViewModel
            {
                SeatNo = s.SeatNo,
                SectionId = s.SectionId
            }).ToList();
        }


        public async Task<int?> CreateOrder(CreateOrder createOrder)
        {
            return await _order.CreateOrderAsync(createOrder);
        }

        //Kalder Interfacet "ISeatServiceAccess.GetSeatsForPerformancItemAsync" og mapper seat med availability status til BaseSeatViewModel.
        public async Task<List<BaseSeatViewModel>> GetSeatsForItem(int performanceItemId)
        {
            return await _seat.GetSeatsForPerformancItemAsync(performanceItemId)
                  ?? new List<BaseSeatViewModel>();
        }



        public async Task<OrderDetailsViewModel> BuildOrderDetails(
                   int customerId,
                   int performanceId,
                   int performanceItemId,
                   List<int> seatNos)
        {
            // hent customer
            var customer = await GetCustomer(customerId);

            // hent performance item

            var performanceitem = await GetPerformanceItem(performanceItemId);

            // hent performance (via item.PerformanceId)
            var performance = await GetPerformance(performanceitem.PerformanceId);

            // hent seats
            var seats = await GetSeatsByIds(seatNos);

            // Map til ViewModel
            return new OrderDetailsViewModel
            {
                CustomerName = customer.Name,
                PerformanceTitle = performance.Title,
                PerformanceDate = performanceitem.Date,
                PerformanceStart = performanceitem.PerformanceStart,
                Seats = seats.Select(s =>
                {
                    decimal multiplier = s.SectionId switch
                    {
                        1 => 1.5m, // A
                        2 => 1.2m, // B
                        3 => 1.0m, // C
                        _ => 1.0m
                    };

                    return new BaseSeatViewModel
                    {
                        SeatNo = s.SeatNo,
                        SectionId = s.SectionId,
                        Price = performance.BasisPrice * multiplier
                    };
                }).ToList()
            };

        }
    }
}
