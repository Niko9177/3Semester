namespace JustTickIt.WebAppMVC.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId {  get; set; }
        public List<Ticket> Tickets { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
