using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;


namespace JustTickIt.RestService.ModelConvert
{
    public class AdminDTOConvert
    {
        public static AdminDTO ToDTO(Adminstrator admin, User user)
        {
            return new AdminDTO
            {
                Id = admin.AdminId,
                Name = user.Name,
                Mail = user.Mail,
                Phone = user.Phone
            };

        }
    }
}
