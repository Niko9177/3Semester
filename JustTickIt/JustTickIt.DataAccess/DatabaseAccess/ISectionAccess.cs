using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface ISectionAccess
    {
        IEnumerable<Section> GetAllSections();
        Section GetSectionById(int id);
        Section GetSectionByType(SectionType type);
    }
}
