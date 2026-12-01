using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface ITicketAccess
    {


        IEnumerable<Ticket> GetTickets();
        Ticket GetTicketById (int targetId);

        IEnumerable<int> GetReservedSeatsFromValidTickets(int pitemId);

        bool DeleteTicket(int ticketNo);

        IEnumerable<Ticket>? GetAllTickets();

        int CreateTicket(int seatNo, int pItemId, int orderId);

        IEnumerable<Ticket> GetTicketsByOrderId(int orderId);

    }
}
