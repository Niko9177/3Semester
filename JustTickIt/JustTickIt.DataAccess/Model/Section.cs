namespace JustTickIt.DataAccess.Model
{
    public class Section
    {
        public int Id { get; }
        public SectionType SectionType { get; }
        public decimal Surcharge { get; }

        public Section(int id, SectionType sectionType, decimal surcharge)
        {
            Id = id;
            SectionType = sectionType;
            Surcharge = surcharge;
        }
    }
}
