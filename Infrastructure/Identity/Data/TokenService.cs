using Application.Common;
using Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Identity.Data
{
    public class TokenService : ITokenService
    {
        private readonly IOptions<JwtSettings> jwtSettings;

        public TokenService(IOptions<JwtSettings> jwtSettings)
        {
            this.jwtSettings = jwtSettings;
        }

        public string GenerateJwtToken(string id, string displayName, string email, string userName, IReadOnlyList<string>? roles = default)
        {
            var issuer = jwtSettings.Value.Issuer;
            var audience = jwtSettings.Value.Audience;
            var durationInDays = jwtSettings.Value.DurationInDays;

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, id),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Email, email)
            };

            if (!string.IsNullOrWhiteSpace(userName))
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.UniqueName, userName));
            }

            claims.AddRange(roles?.Select(r => new Claim(ClaimTypes.Role, r))!);

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Value.Key));
            var cred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(durationInDays),
                signingCredentials: cred
            );

           

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
