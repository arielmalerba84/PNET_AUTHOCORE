using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data.Configurations.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;                
        }
        public string GenerateJwtToken(LoginSecmanResponseDto loginSecmanResponseDto, List<string> permissions, User user, IList<string> perfiles)
        {
            var claims = new List<Claim>
            {
                new Claim("UserIdSecman", loginSecmanResponseDto.id.ToString()),
                new Claim("UserId", user.Id.ToString()),
                new Claim("UserName", user.UserName),   
                new Claim("Email", loginSecmanResponseDto.email),
                new Claim("FullName",loginSecmanResponseDto.fullname),
                new Claim("IsInternal", loginSecmanResponseDto.is_internal.ToString()),
                new Claim("perfiles", string.Join(",", perfiles)),
                new Claim("Permission", string.Join(",", permissions)),
                new Claim("TokenSecman", loginSecmanResponseDto.token)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Siempre en UTC
            var expirationUtc = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);
           
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expirationUtc,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
                
        }
    }
}
