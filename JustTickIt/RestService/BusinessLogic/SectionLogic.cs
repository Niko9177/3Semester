using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class SectionLogic : ISectionLogic
    {
        //Access til section data
        private readonly ISectionAccess _sectionAccess;

        public SectionLogic(ISectionAccess sectionAccess)
        {
            _sectionAccess = sectionAccess;
        }

        public IEnumerable<SectionDTO> GetAllSections()
        {
            var sections = _sectionAccess.GetAllSections();

            //Konverterer alle sections til DTO'er
            return sections.Select(SectionDTOConvert.ToDTO);
        }

        public SectionDTO? GetSectionById(int id)
        {
            var section = _sectionAccess.GetSectionById(id);

            if (section == null)
                return null;

            //Konverterer section til DTO
            return SectionDTOConvert.ToDTO(section);
        }
    }
}
