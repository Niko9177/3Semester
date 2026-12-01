namespace JustTickIt.WebAppMVC.Models
{
    public class TicketViewModel
    {
        public int TicketId { get; set; }
        public int OrderId { get; set; }
        public int SeatNo { get; set; }
        public int PItemId { get; set; }

        //PerformanceItem Data 
        public DateOnly Date { get; set; }
        public TimeOnly PerformanceStart { get; set; }
        public TimeOnly PerformanceEnd { get; set; }
        public int StageNo { get; set; }
    }
}
