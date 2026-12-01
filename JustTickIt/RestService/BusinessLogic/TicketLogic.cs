using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class TicketLogic : ITicketLogic
    {

        private readonly ITicketAccess _ticketAccess;

        //Modtager DataAccess via dependency injection
        public TicketLogic(ITicketAccess ticketAccess)
        {
            _ticketAccess = ticketAccess;
        }

        //Henter alle tickets fra DB og mapper den til DTO'er via vores TicketDTOConvert klasse
        public IEnumerable<TicketDTO> GetAllTickets()
        {
            var tickets = _ticketAccess.GetAllTickets();
            return tickets.Select(TicketDTOConvert.ToDTO);
        }

        //Henter en ticket via ID og mapper den til DTO.
        public TicketDTO GetTicketById(int ticketId)
        {
            var ticket = _ticketAccess.GetTicketById(ticketId);

            //Hvis ticket ikke findes returnerer den null
            if (ticket == null)
                return null;

            //Mapper til DTO
            return new TicketDTO
            {
                TicketId = ticket.TicketId,
                SeatNo = ticket.SeatNo,
                PItemId = ticket.PItemId,
                OrderId = ticket.OrderId
            };
        }

        //Opretter en ny ticket, og returnerer det nye ID
        public int CreateTicket(int seatNo, int pItemId, int orderId)
        {
            if (seatNo <= 0)throw new ArgumentException("SeatNo must be valid");
            if (pItemId <= 0) throw new ArgumentException("PerformanceItemId must be valid");
            if (orderId <= 0) throw new ArgumentException("OrderId must be valid");

            return _ticketAccess.CreateTicket(seatNo, pItemId, orderId);
        }


        //Sletter en ticket
        public bool DeleteTicket(int id)
        {
            return _ticketAccess.DeleteTicket(id);
        }

        public List<TicketDTO> GetTicketsByOrderId(int orderId)
        {
            var tickets = _ticketAccess.GetTicketsByOrderId(orderId);

            //map til DTO 
            return tickets.Select(tickets => new TicketDTO
            {
                TicketId = tickets.TicketId,
                SeatNo = tickets.SeatNo,
                PItemId = tickets.PItemId,
                OrderId = orderId
            }).ToList();

        }
    }
}
