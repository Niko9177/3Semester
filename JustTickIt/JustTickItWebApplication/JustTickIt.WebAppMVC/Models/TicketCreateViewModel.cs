namespace JustTickIt.WebAppMVC.Models
{
   
    public class TicketCreateViewModel
    {
        public int PerformanceItemId { get; set; }

        public string SeatNo { get; set; }
        public string SectionType { get; set; }
        public decimal Price { get; set; }
    }
}
