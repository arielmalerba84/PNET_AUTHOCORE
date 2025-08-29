using NUnit.Framework;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.DtoTest
{
    public class SecurityDtosTest
    {
        [Test]
        public void DeleteUserResponseDto_ShouldInitializeCorrectly()
        {
            var dto = new DeleteUserResponseDto
            {
                Code = 200,
                Message = "User deleted",
                Data = new List<object> { "extra" }
            };

            Assert.AreEqual(200, dto.Code);
            Assert.AreEqual("User deleted", dto.Message);
            Assert.AreEqual(1, dto.Data.Count);
        }

        [Test]
        public void GeneratePasswordDto_ShouldSetPassword()
        {
            var dto = new GeneratePasswordDto { Password = "Secure123!" };
            Assert.AreEqual("Secure123!", dto.Password);
        }

        [Test]
        public void LoginResponseDto_ShouldInitializeAllFields()
        {
            var dto = new LoginResponseDto
            {
                Id = 1,
                Email = "user@test.com",
                FullName = "Test User",
                IsInternal = 1,
                FileNumber = "FN123",
                Roles = new List<string> { "Admin", "User" },
                Token = "jwt-token"
            };

            Assert.AreEqual(1, dto.Id);
            Assert.AreEqual("user@test.com", dto.Email);
            Assert.AreEqual("Test User", dto.FullName);
            Assert.AreEqual(1, dto.IsInternal);
            Assert.AreEqual("FN123", dto.FileNumber);
            Assert.AreEqual(2, dto.Roles.Count);
            Assert.AreEqual("jwt-token", dto.Token);
        }

        [Test]
        public void LogoutResponseDto_ShouldAllowNullValues()
        {
            var dto = new LogoutResponseDto();
            Assert.IsNull(dto.Code);
            Assert.IsNull(dto.Message);
        }

        [Test]
        public void PoliciesDto_ShouldInitializeCorrectly()
        {
            var now = DateTime.UtcNow;
            var dto = new PoliciesDto
            {
                CountSpecialCharacter = 2,
                SpecialCharacter = 1,
                MinimalLengthPassword = 8,
                CantMinimalLetter = 3,
                CantMinimalCapitalLetter = 1,
                CantMinimalNumber = 2,
                Updated = now,
                Created = now.AddDays(-1),
                Message = "Policy OK"
            };

            Assert.AreEqual(2, dto.CountSpecialCharacter);
            Assert.AreEqual(1, dto.SpecialCharacter);
            Assert.AreEqual(8, dto.MinimalLengthPassword);
            Assert.AreEqual("Policy OK", dto.Message);
        }

        [Test]
        public void RecoveryTokenDto_ShouldSetToken()
        {
            var dto = new RecoveryTokenDto { Token = "recovery-token" };
            Assert.AreEqual("recovery-token", dto.Token);
        }

        [Test]
        public void ResetPasswordResponseDto_ShouldSetValues()
        {
            var dto = new ResetPasswordResponseDto
            {
                Code = "200",
                Token = "reset-token"
            };

            Assert.AreEqual("200", dto.Code);
            Assert.AreEqual("reset-token", dto.Token);
        }

        [Test]
        public void SecmanApiResponse_ShouldWrapGenericData()
        {
            var dto = new SecmanApiResponse<string>
            {
                Code = 200,
                Message = "Success",
                Data = "WrappedData"
            };

            Assert.AreEqual(200, dto.Code);
            Assert.AreEqual("Success", dto.Message);
            Assert.AreEqual("WrappedData", dto.Data);
        }

        [Test]
        public void SecmanCreateUserRequestDto_ShouldInitializeCorrectly()
        {
            var now = DateTime.UtcNow;
            var dto = new SecmanCreateUserRequestDto
            {
                Id = 1,
                Email = "new@user.com",
                FullName = "New User",
                NumberOfRetries = 0,
                StatusId = 1,
                LastLogin = now.AddDays(-1),
                Comment = "Test comment",
                Created = now.AddDays(-2),
                Updated = now
            };

            Assert.AreEqual(1, dto.Id);
            Assert.AreEqual("new@user.com", dto.Email);
            Assert.AreEqual("New User", dto.FullName);
            Assert.AreEqual(0, dto.NumberOfRetries);
            Assert.AreEqual(1, dto.StatusId);
            Assert.AreEqual("Test comment", dto.Comment);
        }

        [Test]
        public void SecmanCreateUserResponseDto_ShouldInitializeCorrectly()
        {
            var now = DateTime.UtcNow;
            var dto = new SecmanCreateUserResponseDto
            {
                Id = 2,
                Email = "created@user.com",
                FullName = "Created User",
                NumberOfRetries = 1,
                StatusId = 2,
                LastLogin = now,
                Comment = "Created comment",
                Created = now.AddDays(-3),
                Updated = now
            };

            Assert.AreEqual(2, dto.Id);
            Assert.AreEqual("created@user.com", dto.Email);
            Assert.AreEqual("Created User", dto.FullName);
            Assert.AreEqual("Created comment", dto.Comment);
        }

        [Test]
        public void SecmanRol_ShouldInitializeCorrectly()
        {
            var dto = new SecmanRol
            {
                Id = 1,
                Name = "Admin",
                IsDefault = true
            };

            Assert.AreEqual(1, dto.Id);
            Assert.AreEqual("Admin", dto.Name);
            Assert.IsTrue(dto.IsDefault);
        }

        [Test]
        public void SecmanRolesData_ShouldContainRoles()
        {
            var dto = new SecmanRolesData
            {
                Description = "Roles disponibles",
                RedirectUrl = "/roles",
                Roles = new List<SecmanRol>
                {
                    new SecmanRol { Id = 1, Name = "Admin", IsDefault = true },
                    new SecmanRol { Id = 2, Name = "User", IsDefault = false }
                }
            };

            Assert.AreEqual("Roles disponibles", dto.Description);
            Assert.AreEqual("/roles", dto.RedirectUrl);
            Assert.AreEqual(2, dto.Roles.Count);
        }

        [Test]
        public void SecmanUserDto_ShouldInitializeCorrectly()
        {
            var now = DateTime.UtcNow;
            var dto = new SecmanUserDto
            {
                Id = 99,
                Email = "user@test.com",
                FullName = "Test User",
                Status = "Active",
                CuitCuil = "20-12345678-9",
                Comment = "User comment",
                NumberOfRetries = 0,
                LastLogin = now.AddDays(-1),
                Created = now.AddDays(-10),
                Updated = now,
                Role = new List<string> { "Admin", "User" }
            };

            Assert.AreEqual(99, dto.Id);
            Assert.AreEqual("user@test.com", dto.Email);
            Assert.AreEqual("Test User", dto.FullName);
            Assert.AreEqual("Active", dto.Status);
            Assert.AreEqual("20-12345678-9", dto.CuitCuil);
            Assert.AreEqual(2, dto.Role.Count);
        }

        [Test]
        public void ValidateTokenResponseDto_ShouldInitializeCorrectly()
        {
            var dto = new ValidateTokenResponseDto
            {
                Code = 200,
                Message = "Valid",
                ApplicationId = 1,
                UserId = 99
            };

            Assert.AreEqual(200, dto.Code);
            Assert.AreEqual("Valid", dto.Message);
            Assert.AreEqual(1, dto.ApplicationId);
            Assert.AreEqual(99, dto.UserId);
        }
    }
}