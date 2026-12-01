using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface ISectionLogic
    {
        IEnumerable<SectionDTO> GetAllSections();
        SectionDTO? GetSectionById(int id);
    }
}
