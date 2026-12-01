using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class OrderLogic : IOrderLogic
    {
        //Access til order data og ticket data
        private readonly IOrderAccess _orderAccess;
        private readonly ITicketAccess _ticketAccess;

        public OrderLogic(IOrderAccess inOrderAccess, ITicketAccess inTicketAccess)
        {
            _orderAccess = inOrderAccess;
            _ticketAccess = inTicketAccess;
        }


        //tag en ordre customer har sendt
        //opret ordren i db og få et orderId
        //brug orderId til at oprette alle billetter
        //returnere orderId til controller
        public OrderDTO? CreateOrderWithTickets(CreateOrderDTO postDto)
        {
            // Henter alle sædenumre fra bestillingen
            var seatNumbers = postDto.Tickets.Select(t => t.SeatNo).ToList();

            bool success = _orderAccess.CreateOrderWithTickets(
                postDto.CustomerId,
                postDto.TotalAmount,
                postDto.Tickets.First().PItemId,
                seatNumbers
                );

            if (!success)
                return null;

            //Finder den senest oprettede order
            var latestOrder = _orderAccess.GetOrderAll().LastOrDefault();

            //Konverterer seneste order til DTO
            return latestOrder == null ? null : OrderDTOConvert.ToDTO(latestOrder);
        }

        public IEnumerable<OrderDTO> GetAll()
        {
            IEnumerable<OrderDTO> foundDtos;
            bool withId = true;
            {
                var orders = _orderAccess.GetOrderAll();

                //Returnerer tom liste hvis der ikke findes nogle orders
                return orders == null
                    ? Enumerable.Empty<OrderDTO>()
                    : OrderDTOConvert.ToDTOList(orders);
            }
        }


        public IEnumerable<OrderDTO>? GetOrderAll()
        {
            var order = _orderAccess.GetOrderAll();

            return OrderDTOConvert.ToDTOList(order);
        }

        public OrderDTO? GetOrderById(int orderId)
        {
            //find order fra dataAccess med Id
            var order = _orderAccess.GetOrderById(orderId);

            //hvis ingen blev fundet returner null 
            if (order == null)
            {
                return null;
            }
            else
            {
                //Konverter order til DTO
                return OrderDTOConvert.ToDTO(order);
            }
        }

        public IEnumerable<OrderDTO> GetOrdersByCustomerId(int customerId)
        {
            var res = new List<OrderDTO>();

            var orders = _orderAccess.GetOrdersByCustomerId(customerId);
            if (orders == null)
                return res;

            foreach (var order in orders)
            {
                res.Add(OrderDTOConvert.ToDTO(order));
            }

            return res;
        }

        // Ikke implementerede metoder under
        public bool DeleteOrder(int orderId)
        {
            throw new NotImplementedException();
        }

    }
}

