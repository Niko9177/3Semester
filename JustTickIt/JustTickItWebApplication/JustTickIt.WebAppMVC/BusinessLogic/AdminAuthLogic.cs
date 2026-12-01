using JustTickIt.WebAppMVC.ServiceAccess;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace JustTickIt.WebAppMVC.BusinessLogic
{
    public class AdminAuthLogic
    {

        private readonly IAdminServiceAccess _adminServiceAccess;

        public AdminAuthLogic(IAdminServiceAccess adminServiceAccess)
        {
            _adminServiceAccess = adminServiceAccess;
        }

        public async Task<bool> SignInAdminFromApiAsync(HttpContext context)
        {
            await context.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Admin Id er hardcoded til vores user id 3 som er admin.
            // Ændre til f.eks andet id til fremvisning af authentication
            int Id = 3;

            // kalder API endpointet
            var response = await _adminServiceAccess.GetAdminByIdAsync(Id);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var json = await response.Content.ReadAsStringAsync();

            var token = JsonDocument.Parse(json)
                .RootElement
                .GetProperty("token")
                .GetString();
            
            // Tjekker om token er null eller tom
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Admin token is null or empty. Login failed");
            }
            
            // Gem JWT i cookie
            context.Response.Cookies.Append("jwtToken", token, new CookieOptions
                {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(30)
            });

            // Parse JWT (JWT is the authority)
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

            var claims = new List<Claim>();

            foreach (var claim in jwt.Claims)
            {
                claims.Add(claim.Type switch
                {
                    JwtRegisteredClaimNames.Sub =>
                        new Claim(ClaimTypes.NameIdentifier, claim.Value),

                    JwtRegisteredClaimNames.Email =>
                        new Claim(ClaimTypes.Email, claim.Value),

                    "name" =>
                        new Claim(ClaimTypes.Name, claim.Value),

                    "role" =>
                        new Claim(ClaimTypes.Role, claim.Value),

                    _ =>
                        new Claim(claim.Type, claim.Value)
                });
            }

            //Checker om user er Admin
            bool isAdmin = claims.Any(c =>
                c.Type == ClaimTypes.Role &&
                c.Value == "Admin");

            if (!isAdmin)
            {
                return false; 
            }

            // 
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            //
            await context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true
                }
            );

            return true;
        }
    }
}