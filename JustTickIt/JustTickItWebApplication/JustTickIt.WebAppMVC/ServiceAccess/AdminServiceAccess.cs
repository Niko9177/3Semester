using JustTickIt.WebAppMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class AdminServiceAccess : ServiceConnection, IAdminServiceAccess
    {

        public AdminServiceAccess(IConfiguration config, IHttpContextAccessor accessor)
           : base(config["ServiceUrlToUse"], accessor)
        {
        }

        public async Task<HttpResponseMessage> GetAdminByIdAsync(int adminId)
        {
            // Endpoint til admin token
            UseUrl = BaseUrl + "/api/admins/" + adminId + "/token";

            // Sender POST request til apien
            var response = await CallServicePostAsync(null);

            // Returnerer null hvis request fejler
            if (response == null || !response.IsSuccessStatusCode)
                return null;

            return response;
        }
    }
}
