using JustTickIt.WebAppMVC.Models;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public interface IOrderServiceAccess
    {
        Task<IEnumerable<Order>?> GetOrdersAsync(int id = -1);
        Task<int?> CreateOrderAsync(CreateOrder order);
        
    }
}
