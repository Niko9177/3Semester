using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;


namespace JustTickIt.RestService.BusinessLogic.Jwt
{
    public class AuthenticatorLogic
    {
        private readonly IUserAccess _userAccess;
        private readonly ITokenProvider _tokenProvider;
        private readonly IAdminstratorAccess _adminstratorAccess;


        public AuthenticatorLogic(IUserAccess userAccess, ITokenProvider tokenProvider, IAdminstratorAccess adminstratorAccess)
        {
            _userAccess = userAccess;
            _tokenProvider = tokenProvider;
            _adminstratorAccess = adminstratorAccess;
        }


        public string UserValidate(int userid)
        {
            User? user = _userAccess.GetUserById(userid);

            if (user == null)
                throw new UnauthorizedAccessException("User not found");

            //Tjekker om brugeren har admin rollen
            bool isAdmin =
                _adminstratorAccess.GetAdminstratorById(user.Id ?? 0) != null;

            //Opretter JWT token til brugeren hvis de er admin
            return _tokenProvider.Create(user, isAdmin);
        }
    }
}
