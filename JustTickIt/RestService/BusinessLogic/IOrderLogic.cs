using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface IOrderLogic
    {
        IEnumerable<OrderDTO>? GetOrderAll();
        OrderDTO? GetOrderById(int orderId);
        IEnumerable<OrderDTO> GetOrdersByCustomerId(int customerId);
        OrderDTO CreateOrderWithTickets(CreateOrderDTO postDto);

        // NotImplemented
        bool DeleteOrder(int orderId);

    }
}
