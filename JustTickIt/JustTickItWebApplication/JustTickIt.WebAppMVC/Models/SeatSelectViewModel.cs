namespace JustTickIt.WebAppMVC.Models
{
    public class SeatSelectViewModel
    {
        public int PerformanceItemId { get; set; }
        public List<BaseSeatViewModel> Seats { get; set; }
        public List<SectionViewModel> Sections { get; set; }

    }
}
