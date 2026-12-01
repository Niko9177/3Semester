using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.ModelConvert
{
    public static class TicketDTOConvert
    {
        public static TicketDTO ToDTO(Ticket ticket)
        {
            return new TicketDTO
            {
                TicketId = ticket.TicketId,
                SeatNo = ticket.SeatNo,
                PItemId = ticket.PItemId,
                OrderId = ticket.OrderId
            };

        }
    }
}
