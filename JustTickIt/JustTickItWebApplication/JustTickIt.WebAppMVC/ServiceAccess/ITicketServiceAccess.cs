using JustTickIt.WebAppMVC.Models;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public interface ITicketServiceAccess
    {
           Task<IEnumerable<TicketViewModel>?> GetTicketsAsync(int id = -1); 
    }
}
