namespace JustTickIt.WebAppMVC.Models
{
    public class PerformanceItemsViewModel
    {
        //samlet ViewModel. Til items-viewet som skal have to datatyper 
        public PerformanceViewModel Performance { get; set;  }
        public List<PerformanceItemViewModel> Items { get; set; }
    }
}
