using JustTickIt.WebAppMVC.Models;


namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public interface ICustomerServiceAccess
    {
        Task<IEnumerable<CustomerViewModel>>GetCustomersAsync(int id = -1);
    }
}
