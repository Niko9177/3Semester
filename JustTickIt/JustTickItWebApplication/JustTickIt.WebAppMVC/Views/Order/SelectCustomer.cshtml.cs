using JustTickIt.WebAppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JustTickIt.WebAppMVC.Views.Customer
{
    public class CustomerModel : PageModel
    {
        public List<CustomerModel> Customers { get; set; } = new();

        public int? SelectedCustomerId { get; set; }
    }

}

