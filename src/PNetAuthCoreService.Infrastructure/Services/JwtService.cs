using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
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
        public string GenerateJwtToken(LoginSecmanResponseDto loginSecmanResponseDto, List<string> permissions, int userId)
        {
            var claims = new List<Claim>
            {
                new Claim("UserIdSecman", loginSecmanResponseDto.id.ToString()),
                new Claim("UserId", userId.ToString()),
                new Claim("Email", loginSecmanResponseDto.email),
                new Claim("FullName",loginSecmanResponseDto.fullname),
                new Claim("IsInternal", loginSecmanResponseDto.is_internal.ToString()),
                new Claim("Permission", string.Join(",", permissions)),
                new Claim("TokenSecman", loginSecmanResponseDto.token)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                
                //issuer: _jwtSettings.Issuer,
                //audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.ToArgentinaTime().AddMinutes(_jwtSettings.ExpirationInMinutes),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
                
        }
    }
}
