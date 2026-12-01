using JustTickIt.WebAppMVC.Models;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public interface IAdminServiceAccess
    {
        Task<HttpResponseMessage> GetAdminByIdAsync(int adminId);
    }
}