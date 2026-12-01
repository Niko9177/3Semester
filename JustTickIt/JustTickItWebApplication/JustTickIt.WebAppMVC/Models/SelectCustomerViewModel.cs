using JustTickIt.WebAppMVC.Models;
namespace JustTickIt.WebAppMVC.Models
{
    public class SelectCustomerViewModel
    {
        // viser customersne der er tilgængelige at vælge imellem
        public List<CustomerViewModel> Customers { get; set; } = new();

        // valgte customer bliver posted tilbage til server
        public int? SelectedCustomerId { get; set; }
    }
}