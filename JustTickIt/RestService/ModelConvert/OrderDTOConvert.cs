using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.ModelConvert
{
    public static class OrderDTOConvert
    {
        // Konverter en Order → OrderDTO
        public static OrderDTO ToDTO(Order order)
        {
            return new OrderDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Tickets = order.Tickets
                .Select(t => TicketDTOConvert
                .ToDTO(t))
                .ToList()
            };
        }

        public static Order ToModel(OrderDTO dto)
        {
            return new Order
            {
                OrderId = dto.OrderId,
                CustomerId = dto.CustomerId,
                OrderDate = dto.OrderDate,
                TotalAmount = dto.TotalAmount
            };
        }

        // Konverter en collection af Ordres -> List<OrderDTO>. Brug af Linq og lambda
        public static IEnumerable<OrderDTO> ToDTOList(IEnumerable<Order> orders)
        {
            return orders.Select(order => ToDTO(order));
        }
    }
}

