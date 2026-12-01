namespace JustTickIt.DataAccess.Model
{
    public class Order
    {
        public Order()
        {
            Tickets = new List<Ticket>();
        }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateOnly OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<Ticket> Tickets { get; set; }
        public Customer Customer { get; set; }

    }
}
