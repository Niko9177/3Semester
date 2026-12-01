using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class UserLogic : IUserLogic
    {
        //Access til user data, customer data og admin data
        private readonly IUserAccess _userAccess;
        private readonly ICustomerAccess _customerAccess;
        private readonly IAdminstratorAccess _adminstratorAccess;
        public UserLogic(IUserAccess inUserAccess, ICustomerAccess inCustomerAccess, IAdminstratorAccess inAdminstratorAccess)
        {
            _userAccess = inUserAccess;
            _customerAccess = inCustomerAccess;
            _adminstratorAccess = inAdminstratorAccess;
        }


        //Henter alle useres med mulighed for rolle-filter
        public IEnumerable<UserDTO?>? GetUserAll(string? role = null)
        {
            var users = _userAccess.GetUserAll();
            if (users == null)
                return Enumerable.Empty<UserDTO?>();
            List<UserDTO?> dtoList = new List<UserDTO?>();

            foreach (User user in users)
            {
                //Tjekker brugerens roller
                bool isCustomer = _customerAccess.GetCustomerById(user.Id ?? 0) != null;
                bool isAdmin = _adminstratorAccess.GetAdminstratorById(user.Id ?? 0) != null;

                //rolle filter, continue betyder spring denne user over 
                //Brugere bliver filtreret ud fra rolle
                if (role != null)
                {
                    if (role.Equals("Customer", StringComparison.OrdinalIgnoreCase) && !isCustomer)
                        continue;

                    if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase) && !isAdmin)
                        continue;
                }

                dtoList.Add(UserDTOConvert.ToDTO(user, isCustomer, isAdmin));
            }
            return dtoList;
        }

        public UserDTO? GetById(int id)
        {
            var user = _userAccess.GetUserById(id);
            if (user == null)
                return null;

            //Tjekker om brugeren er customer eller admin
            bool isCustomer = _customerAccess.GetCustomerById(id) != null;
            bool isAdmin = _adminstratorAccess.GetAdminstratorById(id) != null;

            //Returnerer bruger som DTO
            return UserDTOConvert.ToDTO(user, isCustomer, isAdmin);
        }
    }
}
