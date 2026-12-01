using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.ModelConvert
{
    public static class UserDTOConvert
    {
        //Konverterer et User objekt til et UserDTO objekt
        public static UserDTO? ToDTO(User? user, bool isCustomer, bool isAdmin)
        {
            if (user == null)
            {
                return null;
            }
            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Mail = user.Mail,
                Phone = user.Phone,
                IsCustomer = isCustomer,
                IsAdmin = isAdmin
            };
        }

    }
}
