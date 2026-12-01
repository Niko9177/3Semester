using JustTickIt.WebAppMVC.BusinessLogic;
using JustTickIt.WebAppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace JustTickIt.WebAppMVC.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderFlowLogic _logic;
        public OrderController(OrderFlowLogic logic)
        {
            _logic = logic;
        }

        //vælg kunde 
        [HttpGet]
        public async Task<IActionResult> SelectCustomer()
        {
            // Slet JWT-tokenet for at sikre, at brugeren starter en ny session
            Response.Cookies.Delete("jwtToken");
            var customers = await _logic.GetCustomers();
            var vm = new SelectCustomerViewModel
            {
                Customers = customers
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult SelectCustomer(int SelectedCustomerId)
        {
            HttpContext.Session.SetInt32("CustomerId", SelectedCustomerId);
            return RedirectToAction(nameof(SelectPerformance));
        }
        //vælg performance 
        [HttpGet]
        public async Task<IActionResult> SelectPerformance()
        {
            var performances = await _logic.GetPerformances();
            return View(performances);
        }
        [HttpPost]
        public IActionResult SelectPerformance(int performanceId)
        {
            HttpContext.Session.SetInt32("PerformanceId", performanceId);
            return RedirectToAction(nameof(SelectPerformanceItem), new { performanceId });
        }

        // vælg performanceItem
        [HttpGet]
        public async Task<IActionResult> SelectPerformanceItem(int performanceId)
        {
            HttpContext.Session.SetInt32("PerformanceId", performanceId);


            var items = await _logic.GetItems(performanceId);
            var performance = await _logic.GetPerformance(performanceId);
            var vm = new PerformanceItemsViewModel
            {
                Performance = performance,
                Items = items
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult SelectPerformanceItemPost(List<int> seatNos, int performanceItemId)
        {
            HttpContext.Session.SetInt32("PerformanceItemId", performanceItemId);
            HttpContext.Session.SetString(
        "SeatNos",
        JsonConvert.SerializeObject(seatNos)
    );

            return RedirectToAction(nameof(OrderDetails));
        }

        // vælg sæder
        [HttpGet]
        public async Task<IActionResult> SelectSeats(int performanceItemId)
        {
            HttpContext.Session.SetInt32("PerformanceItemId", performanceItemId);

            var seats = await _logic.GetSeatsForItem(performanceItemId);

            var model = new SeatSelectViewModel
            {
                PerformanceItemId = performanceItemId,
                Seats = seats ?? new List<BaseSeatViewModel>(),
                Sections = new List<SectionViewModel>
        {
            new SectionViewModel {Id = 1, SectionType = "A", Surcharge = 1.5m},
            new SectionViewModel {Id = 2, SectionType = "B", Surcharge = 1.2m},
            new SectionViewModel {Id = 3, SectionType = "C", Surcharge = 1.0m}
        }
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult SelectSeats(string seatNos)
        {
            var seatList = string.IsNullOrEmpty(seatNos)
                ? new List<int>() : seatNos.Split(',').Select(int.Parse).ToList();

            HttpContext.Session.SetString("SeatNos", JsonConvert.SerializeObject(seatList));

            return RedirectToAction(nameof(OrderDetails));
        }

        // order overview
        [HttpGet]
        public async Task<IActionResult> OrderDetails()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var performanceId = HttpContext.Session.GetInt32("PerformanceId");
            var itemId = HttpContext.Session.GetInt32("PerformanceItemId");
            var seatJson = HttpContext.Session.GetString("SeatNos");

            if (customerId == null || performanceId == null || itemId == null || seatJson == null)
                return RedirectToAction(nameof(SelectCustomer));

            var seatNos = JsonConvert.DeserializeObject<List<int>>(seatJson);
            var vm = await _logic.BuildOrderDetails(
                customerId.Value,
                performanceId.Value,
                itemId.Value,
                seatNos);
            return View(vm);

        }

        //bekræft ordre 
        [HttpGet]
        public IActionResult Confirm()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmPost()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            var itemId = HttpContext.Session.GetInt32("PerformanceItemId");
            var seatJson = HttpContext.Session.GetString("SeatNos");

            if (customerId == null || itemId == null || seatJson == null)
                return RedirectToAction(nameof(SelectCustomer));

            // Konverterer JSON string til liste af seat IDs
            var seatNos = JsonConvert.DeserializeObject<List<int>>(seatJson);
            var performanceitem = await _logic.GetPerformanceItem(itemId.Value);
            var performance = await _logic.GetPerformance(performanceitem.PerformanceId);

            var seats = await _logic.GetSeatsByIds(seatNos);

            // Beregner totalprisen baseret på sektionernes price multiplier.
            // Bemærk at det blot er for visning af hvordan logikken ville virke.
            decimal TotalPriceFromSeats = seats.Sum(s =>
            {
                decimal multiplier = s.SectionId switch
                {
                    1 => 1.5m,
                    2 => 1.2m,
                    3 => 1.0m,
                    _ => 1.0m
                };

                return performance.BasisPrice * multiplier;
            });

            // Opretter Order DTO som sendes videre til API via serviceaccess laget
            var createOrder = new CreateOrder
            {
                CustomerId = customerId.Value,
                TotalAmount = TotalPriceFromSeats,
                Tickets = seatNos.Select(s => new CreateTicket
                {
                    SeatNo = s,
                    PItemId = itemId.Value
                }).ToList()
            };
            // Forsøger at oprette ordren i databasen
            int? orderId = await _logic.CreateOrder(createOrder);

            if (orderId == null)
            {
                TempData["Error"] = "Et eller flere sæder er allerede taget. Vælg venligst nye sæder.";
                return RedirectToAction(nameof(SelectSeats), new { performanceItemId = itemId });
            }
            // Redirect til "ConfirmOrder.cshtml" hvis ordreren successfuldt retunerer et orderId/gemmes i databasen med id
            return RedirectToAction("ConfirmOrder", "Order", new { id = orderId });
        }
        // retunerer et den gemte orders id i et confirmation vindue
        public IActionResult ConfirmOrder(int id)
        {
            return View(id);
        }

    }


}