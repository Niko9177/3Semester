using Microsoft.AspNetCore.Mvc;

namespace JustTickIt.WebAppMVC.Models
{
    public class PerformanceItemViewModel
    {
        public int PerformanceId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly PerformanceStart { get; set; }
        public TimeOnly PerformanceEnd { get; set; }
        public int PerformanceItemId { get; set; }
        public int StageNo { get; set; }
    }

}

