using JustTickIt.WebAppMVC.Models;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public interface IPerformanceServiceAccess
    {
        Task<IEnumerable<Performance>?> GetPerformancesAsync(int id = -1);
    }
}