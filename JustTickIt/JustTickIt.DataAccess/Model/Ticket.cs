namespace JustTickIt.DataAccess.Model
{
    public class Ticket
    {

        //tom constructor
        public Ticket() { }

        //constructor til oprettelse af en ny Ticket /før Db insert
        public Ticket(int seatNo, int pItemId, int orderId)
        {
            SeatNo = seatNo;
            PItemId = pItemId;
            OrderId = orderId;
        }

        public int TicketId { get; set; }
        public int OrderId { get; set; }
        public int SeatNo { get; set; }
        public int PItemId { get; set; }
    }
}
