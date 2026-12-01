using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.ModelConvert

{
    public static class PerformanceDTOConvert
    {
        // Konverter en performance to a DTO 

        public static PerformanceDTO ToDTO(Performance performance)
        {
            return new PerformanceDTO
            {
                PerformanceId = performance.PerformanceId,
                Title = performance.Title,
                BasisPrice = performance.BasisPrice,
                Description = performance.Description,

            };

        }


        // DTO - Model 
        public static Performance ToModel(PerformanceDTO dto)
        {
            return new Performance
            {
                PerformanceId = dto.PerformanceId,
                Title = dto.Title,
                BasisPrice = dto.BasisPrice,
                Description = dto.Description,

            };
        }


        public static IEnumerable<PerformanceDTO> ToDTOList(IEnumerable<Performance> performances) {

            return performances.Select(p => ToDTO(p));
        }

        
    }
}
