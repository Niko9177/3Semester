using JustTickIt.WebAppMVC.Models;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public interface ISeatServiceAccess
    {
        Task<IEnumerable<Seat>?>GetSeatsAsync(int id = -1);
        Task<List<BaseSeatViewModel>?> GetSeatsByIdsAsync(List<int> ids);
        Task<List<BaseSeatViewModel>?> GetSeatsForPerformancItemAsync(int performanceItemId);
    }
}
