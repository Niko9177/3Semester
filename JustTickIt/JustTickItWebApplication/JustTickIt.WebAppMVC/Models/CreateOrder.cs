namespace JustTickIt.WebAppMVC.Models
{
    public class CreateOrder
    {   
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CreateTicket> Tickets { get; set; }
    }
}
