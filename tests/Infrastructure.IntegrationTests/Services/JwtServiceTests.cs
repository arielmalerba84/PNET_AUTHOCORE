using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NUnit.Framework;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Infrastructure.Data.Configurations.Settings;
using PNetAuthCoreService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Services
{
    public class JwtServiceTests
    {
        private JwtService _jwtService;
        private JwtSettings _jwtSettings;

        [SetUp]
        public void Setup()
        {
            _jwtSettings = new JwtSettings()
            {
                Secret = "supersecretkeyforunittest123456789",
                ExpirationInMinutes = 15
            };

            var options = Options.Create(_jwtSettings);
            _jwtService = new JwtService(options);
        }

        [Test]
        public void GenerateJwtToken_ShouldGenerateValidToken_WithExpectedClaims()
        {
            // Arrange
            var loginSecmanDto = new LoginSecmanResponseDto
            {
                id = 1,
                email = "user@test.com",
                fullname = "Test User",
                is_internal = 1,
                token = "secman-token-xyz"
            };

            var permissions = new List<string>
            {
                "Admin", "User"
            };
            int userId = 42;

            // Act
            var tokenString = _jwtService.GenerateJwtToken(loginSecmanDto, permissions, userId);

            //Assert
            Assert.IsFalse(string.IsNullOrEmpty(tokenString));

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

            tokenHandler.ValidateToken(tokenString, new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out var validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            Assert.AreEqual("1", jwtToken.Claims.First(c => c.Type == "UserIdSecman").Value);
            Assert.AreEqual("42", jwtToken.Claims.First(c => c.Type == "UserId").Value);
            Assert.AreEqual("user@test.com", jwtToken.Claims.First(c => c.Type == "Email").Value);
            Assert.AreEqual("Test User", jwtToken.Claims.First(c => c.Type == "FullName").Value);
            Assert.AreEqual("1", jwtToken.Claims.First(c => c.Type == "IsInternal").Value);
            Assert.AreEqual("Admin,User", jwtToken.Claims.First(c => c.Type == "Permission").Value);
            Assert.AreEqual("secman-token-xyz", jwtToken.Claims.First(c => c.Type == "TokenSecman").Value);
        }

        [Test]
public void GenerateJwtToken_ShouldRespectExpirationTime()
        {
            // Arrange
            var loginSecmanDto = new LoginSecmanResponseDto
            {
                id = 1,
                email = "user@test.com",
                fullname = "Test User",
                is_internal = 1,
                token = "secman-token-xyz"
            };

            var permissions = new List<string>();
            int userId = 42;

            //Act
            var tokenString = _jwtService.GenerateJwtToken(loginSecmanDto,permissions, userId);

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(tokenString);

            // Reference times
            var expectedMin = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes - 1);
            var expectedMax = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes + 1);

            // Assert
            Assert.That(jwtToken.ValidTo, Is.GreaterThan(DateTime.UtcNow));
            Assert.That(jwtToken.ValidTo, Is.InRange(expectedMin, expectedMax));
        }
    }
}
