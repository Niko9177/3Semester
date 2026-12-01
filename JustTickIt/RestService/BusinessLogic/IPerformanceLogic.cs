using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface IPerformanceLogic
    {
        List<PerformanceDTO> GetPerformances();
        PerformanceDTO? GetPerformanceById(int id);
        PerformanceDTO? GetPerformanceByTitle(string title);
        PerformanceDTO? CreatePerformance(PerformanceDTO performanceToAdd);
    }
}
