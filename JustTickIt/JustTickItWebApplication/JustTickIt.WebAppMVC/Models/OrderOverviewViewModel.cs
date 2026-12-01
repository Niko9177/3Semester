namespace JustTickIt.WebAppMVC.Models
{
    public class OrderOverviewViewModel
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public int TicketCount {  get; set; }

    }
}
