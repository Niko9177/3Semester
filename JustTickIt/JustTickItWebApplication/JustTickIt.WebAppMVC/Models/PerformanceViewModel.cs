namespace JustTickIt.WebAppMVC.Models
{
    public class PerformanceViewModel
    {
        public int PerformanceId { get; set; }
        public string Title { get; set; }
        public decimal BasisPrice { get; set; }
        public string Description { get; set; }
        public string ImagePath {  get; set; }
    }
}
