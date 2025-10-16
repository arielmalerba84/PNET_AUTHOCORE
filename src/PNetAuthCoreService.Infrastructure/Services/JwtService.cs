using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data.Configurations.Settings;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;
        private static readonly ConcurrentDictionary<string, DateTime> _blacklist = new();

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
                new Claim("FullName", loginSecmanResponseDto.fullname),
                new Claim("IsInternal", loginSecmanResponseDto.is_internal.ToString()),
                new Claim("IsRoot",user.IsRoot.ToString()),
                new Claim("perfiles", string.Join(",", perfiles)),
                new Claim("Permission", string.Join(",", permissions)),
                new Claim("TokenSecman", loginSecmanResponseDto.token)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public ResultResponse<bool> Logout(string token)
        {
            token = token.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

            var handler = new JwtSecurityTokenHandler();
            try
            {
                var jwtToken = handler.ReadJwtToken(token);
                var expiration = jwtToken.ValidTo.ToUniversalTime();

                // Guardamos el token en la blacklist
                _blacklist[token] = expiration;

                return ResultResponse<bool>.Ok(true);
            }
            catch
            {
                return ResultResponse<bool>.Failure(
                    new Error(ErrorCodeResponse.Unauthorized, "Token inválido o mal formado.")
                );
            }
        }

        public bool IsTokenBlacklisted(string token)
        {
            token = token.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

            // Limpiamos los expirados
            foreach (var item in _blacklist.Where(x => x.Value <= DateTime.UtcNow).Select(x => x.Key).ToList())
                _blacklist.TryRemove(item, out _);

            return _blacklist.ContainsKey(token);
        }

        public ResultResponse<bool> ValidateToken(string token)
        {
            token = token.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

            // Si está en blacklist => no pasa
            if (IsTokenBlacklisted(token))
                return ResultResponse<bool>.Failure(
                    new Error(ErrorCodeResponse.Unauthorized, "El token fue invalidado (logout).")
                );

            var handler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

            try
            {
                handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuer = false,
                    ValidateAudience = false
                }, out _);

                return ResultResponse<bool>.Ok(true);
            }
            catch (SecurityTokenExpiredException)
            {
                return ResultResponse<bool>.Failure(
                    new Error(ErrorCodeResponse.Unauthorized, "El token ha expirado.")
                );
            }
            catch
            {
                return ResultResponse<bool>.Failure(
                    new Error(ErrorCodeResponse.Unauthorized, "El token no es válido.")
                );
            }
        }
    }
}
