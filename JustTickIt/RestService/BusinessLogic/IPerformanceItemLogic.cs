using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface IPerformanceItemLogic
    {
        IEnumerable<PerformanceItemDTO?>? GetAll();
        PerformanceItemDTO? GetById(int Id);
        IEnumerable<SeatAvailabilityDTO> GetSeatsWithAvailability(int pItemId);
        IEnumerable<PerformanceItemDTO> GetPerformanceItemsByPerformance(int performanceId);
    }
}
