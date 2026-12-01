namespace JustTickIt.RestService.DTO
{
    public class PerformanceItemDTO
    {
        public int PerformanceItemId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly PerformanceStart { get; set; }
        public TimeOnly PerformanceEnd { get; set; }
        public int PerformanceId { get; set; }
        public int StageNo { get; set; }
    }
}
