using JustTickIt.WebAppMVC.Models;

namespace JustTickIt.WebAppMVC.ServiceAccess
{


    public interface IPerformanceItemServiceAccess
    {
        Task<IEnumerable<PerformanceItem>?> GetPerformanceItemsAsync(int id = -1);
        Task<PerformanceItem?> GetPerformanceItemByIdAsync(int performanceItemId);
    }

}
