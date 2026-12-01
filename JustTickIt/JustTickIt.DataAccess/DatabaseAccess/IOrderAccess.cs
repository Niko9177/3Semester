using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface IOrderAccess
    {
        IEnumerable<Order>? GetOrderAll();
        Order? GetOrderById(int orderId);
        IEnumerable<Order> GetOrdersByCustomerId(int customerId);
        int CreateOrder(int customerId, decimal totalAmount);
        bool CreateOrderWithTickets(int customerId, decimal totalAmount, int pItemId, List<int> seatNumbers);

        // NotImplemented
        bool DeleteOrder(int orderId);
       
    }
}
