using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RealTimeStream.Application.Interfaces;
using RealTimeStream.Domain.Entities;

namespace RealTimeStream.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration config)
        {
            var tokenKey = config["TokenKey"] ?? "Une_Cle_Tres_Longue_Et_Securisee_De_Plus_De_32_Caracteres";
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
        }

       public string CreateToken(User user)
{
    var claims = new List<Claim>
    {
        // 1. On utilise NameIdentifier pour l'ID (au lieu de NameId)
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), 
        
        // 2. On utilise Name pour le pseudo
        new Claim(ClaimTypes.Name, user.Username),
        
        new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
    };

    // ... reste du code identique ...

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}