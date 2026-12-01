namespace JustTickIt.DataAccess.Model
{
    public class PerformanceItem
    {
        public PerformanceItem()
        {
        }
        public PerformanceItem(DateOnly inDate, TimeOnly inPerformanceStart, TimeOnly inPerformanceEnd, int inPerformanceId, int inStageNo)
        {
            Date = inDate;
            PerformanceStart = inPerformanceStart;
            PerformanceEnd = inPerformanceEnd;
            PerformanceId = inPerformanceId;
            StageNo = inStageNo;

        }
        public int PerformanceItemId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly PerformanceStart { get; set; }
        public TimeOnly PerformanceEnd { get; set; }
        public int PerformanceId { get; set; }
        public int StageNo { get; set; }
        public Performance Performance { get; set; }
    }
}