using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface IAdminLogic
    {
        Task<AdminDTO?> GetAdminById(int id);

        // NotImplemented
        IEnumerable<AdminDTO?>? GetAll();
    }
}
