using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface IUserLogic
    {
        IEnumerable<UserDTO?>? GetUserAll(string? role = null);
        UserDTO? GetById(int id);
    }

}
