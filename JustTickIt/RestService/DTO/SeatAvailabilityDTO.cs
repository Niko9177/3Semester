using JustTickIt.DataAccess.Model;

namespace JustTickIt.RestService.DTO
{
    public class SeatAvailabilityDTO
    {
        public int SeatNo { get; set; }
        public SectionType Section { get; set; }
        public int SectionId {  get; set; }
        public bool Available { get; set; }
        public decimal Price { get; set; }
    }
}
