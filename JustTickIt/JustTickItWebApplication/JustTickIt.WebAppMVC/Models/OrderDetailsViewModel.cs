namespace JustTickIt.WebAppMVC.Models
    
{
    public class OrderDetailsViewModel
    {
        public string CustomerName { get; set; }
        public string PerformanceTitle { get; set; }
        public DateOnly PerformanceDate { get; set; }
        public TimeOnly PerformanceStart { get; set; }
       
        public List<BaseSeatViewModel> Seats { get; set; } = new();
    }
   
}

