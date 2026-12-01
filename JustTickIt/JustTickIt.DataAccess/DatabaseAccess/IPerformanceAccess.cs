using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface IPerformanceAccess
    {
        IEnumerable<Performance>? GetPerformanceAll();
        Performance? GetPerformanceByTitle(string title);
        Performance? GetPerformanceById(int performanceId);
        int CreatePerformance(Performance performanceToAdd);

        // NotImplemented
        bool UpdatePerformance(Performance performanceToUpdate);
        bool DeletePerformance(int PerformanceId);

    }
}
