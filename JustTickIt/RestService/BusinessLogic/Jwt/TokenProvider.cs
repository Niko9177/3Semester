using JustTickIt.DataAccess.Model;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace JustTickIt.RestService.BusinessLogic.Jwt
{
    public class TokenProvider : ITokenProvider
    {
        private readonly IConfiguration _configuration;

        public TokenProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Create(User user, bool isAdmin)

        {
            //Henter secret key fra appsettings.json
            string secretKey = _configuration["Jwt:Secret"]
                ?? throw new InvalidOperationException("JWT Secret missing");

            var securityKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            //Bruges til at signere JWT token med SHA256 kryptering
            var credentials =
                new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //"Claims" er de oplysninger som gemmes i tokenet
            var claims = new List<Claim>
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.Name),
            new Claim(JwtRegisteredClaimNames.Email, user.Mail),
            new Claim(JwtRegisteredClaimNames.PhoneNumber, user.Phone ?? "")
            };

            //Tilføjer admin rollen til token hvis brugeren er admin. Dette er altid tilfældet
            if (isAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }


            //Beskriver hvordan tokenet skal oprettes
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:ExpirationInMinutes")), //Sætter udløbstid på token
                SigningCredentials = credentials,
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var handler = new JsonWebTokenHandler();

            //Generer og returnerer JWT token
            return handler.CreateToken(tokenDescriptor);
        }
    }
}
