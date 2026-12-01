using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.ModelConvert
{
    public static class PerformanceItemDTOConverter
    {
        // Konverter en PerformanceItem → PerformanceItemDTO
        public static PerformanceItemDTO ToDTO(PerformanceItem performanceItem)
        {
            return new PerformanceItemDTO
            {
                PerformanceId = performanceItem.PerformanceId,
                PerformanceItemId = performanceItem.PerformanceItemId,
                PerformanceStart = performanceItem.PerformanceStart,
                PerformanceEnd = performanceItem.PerformanceEnd,
                StageNo = performanceItem.StageNo,
                Date = performanceItem.Date
            };
        }

        public static PerformanceItem ToModel(PerformanceItemDTO dto)
        {
            return new PerformanceItem
            {
                PerformanceId = dto.PerformanceId,
                PerformanceItemId = dto.PerformanceItemId,
                PerformanceStart = dto.PerformanceStart,
                PerformanceEnd = dto.PerformanceEnd,
                StageNo = dto.StageNo,
                Date = dto.Date
            };
        }

        // Konverter en collection af PerformanceItems → List<PerformanceItemDTO>. Brug af Linq og lambda
        public static IEnumerable<PerformanceItemDTO> ToDTOList(IEnumerable<PerformanceItem> performanceItems)
        {
            return performanceItems.Select(performanceItem => ToDTO(performanceItem));
        }
    }
}

