namespace JustTickIt.WebAppMVC.Models
{
    public class PerformanceItem
    {
        public int PerformanceItemId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly PerformanceStart { get; set; }
        public TimeOnly PerformanceEnd { get; set; }
        public int PerformanceId { get; set; }
        public int stageNo { get; set; }

    }
}
