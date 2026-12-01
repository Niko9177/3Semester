namespace JustTickIt.DataAccess.Model
{
    public class Seat
    {
        public int seatNo { get; }
        public int sectionId { get; }
        public Section? Section { get; }
        public Seat(int seatNo, Section section)
        {
            this.seatNo = seatNo;
            sectionId = section.Id;
            Section = section;
        }
    }
}
