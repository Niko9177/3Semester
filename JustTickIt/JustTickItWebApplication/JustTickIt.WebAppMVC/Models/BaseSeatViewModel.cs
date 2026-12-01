namespace JustTickIt.WebAppMVC.Models
{
    public class BaseSeatViewModel
    {
        public int SeatNo { get; set; }
        public int SectionId { get; set; }
        public bool Available { get; set; }
        public decimal Price { get; set; }
    }
}
