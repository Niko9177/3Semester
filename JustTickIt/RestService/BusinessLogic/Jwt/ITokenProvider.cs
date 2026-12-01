using JustTickIt.RestService.DTO;
using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.BusinessLogic;

namespace JustTickIt.RestService.BusinessLogic.Jwt
{
    public interface ITokenProvider
    {
        string Create(User user, bool isAdmin);
    }
}
