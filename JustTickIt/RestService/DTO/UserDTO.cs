using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace JustTickIt.RestService.DTO
{
    public class UserDTO 
    {
        public int? Id{  get; set; }
        public string? Name{ get; set; }
        public string Mail { get; set; }
        public string? Phone { get; set; }

        public bool IsCustomer { get; set; }
        public bool IsAdmin {  get; set; }
    }
}
