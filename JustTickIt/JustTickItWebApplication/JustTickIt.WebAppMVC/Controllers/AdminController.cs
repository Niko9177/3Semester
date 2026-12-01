using JustTickIt.WebAppMVC.BusinessLogic;
using JustTickIt.WebAppMVC.Models;
using JustTickIt.WebAppMVC.ServiceAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;


namespace JustTickIt.WebAppMVC.Controllers
{

    public class AdminController : Controller
    {
        private readonly IOrderServiceAccess _orderAccess;
        private readonly AdminAuthLogic _authLogic;

        public AdminController(
            IOrderServiceAccess orderAccess,
            AdminAuthLogic authLogic)
        {
            _orderAccess = orderAccess;
            _authLogic = authLogic;
        }

        // Login actionen må tilgås uden at være logget ind
        [AllowAnonymous]
        public async Task<IActionResult> Login()
        {
            // Forsøger at logge ind som admin med via API - JWT
            bool success = await _authLogic
                .SignInAdminFromApiAsync(HttpContext);

            // Hvis login fejler
            if (!success)
            {
                // Generer et tilfældigt fejl-ID (kan bruges til debugging) I den perfekte verden
                // ville Iderne være sat til renfaktisk at give konstruktiv information
                Random random = new Random();
                long errorId = random.Next(10000000, 99999999);
                TempData["ErrorMessage"] = $"Kun admins har adgang til denne side. Error Code 403. Fejl ID: {errorId}";

                // Redirect til forsiden
                return RedirectToAction("Index", "Home");
            }
            // Hvis login lykkes → gå til admin dashboard
            return RedirectToAction(nameof(Index));
        }

        // Kun brugere med rollen "Admin" må tilgå denne action
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            // Hent alle ordrer fra API
            var orders = await _orderAccess.GetOrdersAsync();

            // Mapper fra Order til ViewModel. Sikrer seperation of concerns ved igennem en viewmodel
            var vm = orders.Select(o => new OrderOverviewViewModel
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                TotalAmount = o.TotalAmount,
                TicketCount = o.Tickets?.Count ?? 0
            }).ToList();
            return View("AdminDashboard", vm);
        }

        public IActionResult Logout()
        {
            // Sletter JWT fra cookies
            HttpContext.Response.Cookies.Delete("jwtToken");
            return RedirectToAction("Index", "Home");
        }
    }
}
