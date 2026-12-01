using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.ModelConvert
{
    public static class SectionDTOConvert
    {
        public static SectionDTO ToDTO(Section section)
        {
            return new SectionDTO
            {
                Id = section.Id,
                SectionType = section.SectionType.ToString(),
                Surcharge = section.Surcharge
            };
        }
    }
}
