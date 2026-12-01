using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface IPerformanceItemAccess
    {
        IEnumerable<PerformanceItem> GetPerformanceItemAll();
        PerformanceItem? GetPerformanceItemById(int PerformanceItemId);

        // NotImplemented
        int CreatePerformanceItem(PerformanceItem itemToAdd);
        bool UpdatePerformanceItem(PerformanceItem itemToUpdate);
        bool DeletePerformanceItem(int PerformanceItemId);
    }
}
