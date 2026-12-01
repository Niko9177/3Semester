using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface ITicketLogic
    {
        IEnumerable<TicketDTO> GetAllTickets();
        TicketDTO? GetTicketById(int id);
        int CreateTicket(int  seatNo, int pItemId, int orderId);
        bool DeleteTicket(int id);
        List<TicketDTO> GetTicketsByOrderId(int orderId);
    }
}
