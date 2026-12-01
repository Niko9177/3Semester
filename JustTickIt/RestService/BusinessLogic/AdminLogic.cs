using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class AdminLogic : IAdminLogic

    {
        //Database access til administrator data og user data
        private IAdminstratorAccess _administrator;
        private IUserAccess _userAccess;

        public AdminLogic(IAdminstratorAccess adminstratorAccess, IUserAccess userAccess)
        {
            _administrator = adminstratorAccess;
            _userAccess = userAccess;
        }

        public async Task<AdminDTO?> GetAdminById(int id)
        {
            //Henter admin fra databasen
            var admin = _administrator.GetAdminstratorById(id);
            if (admin == null)
                return null;

            //Henter tilhørende bruger data
            var user = _userAccess.GetUserById(id);
            if (user == null)
                return null;

            //Samler admin + user data i ét DTO objekt
            return AdminDTOConvert.ToDTO(admin, user);

        }

        // Ikke implementerede metoder under
        public IEnumerable<AdminDTO?>? GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
