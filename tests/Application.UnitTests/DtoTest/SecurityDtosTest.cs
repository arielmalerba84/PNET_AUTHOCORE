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
            var dto = new LoginSecmanResponseDto
            {
                id = 1,
                email = "user@test.com",
                fullname = "Test User",
                is_internal = 1,
                file_number = "FN123",
                roles = new List<string> { "Admin", "User" },
                token = "jwt-token"
            };

            Assert.AreEqual(1, dto.id);
            Assert.AreEqual("user@test.com", dto.email);
            Assert.AreEqual("Test User", dto.fullname);
            Assert.AreEqual(1, dto.is_internal);
            Assert.AreEqual("FN123", dto.file_number);
            Assert.AreEqual(2, dto.roles.Count);
            Assert.AreEqual("jwt-token", dto.token);
        }

        [Test]
        public void LogoutResponseDto_ShouldAllowNullValues()
        {
            var dto = new LogoutResponseDto();
            Assert.IsNull(dto.code);
            Assert.IsNull(dto.message);
        }

        [Test]
        public void PoliciesDto_ShouldInitializeCorrectly()
        {
            var now = DateTime.UtcNow;
            var dto = new PoliciesDto
            {
                count_special_character = 2,
                special_character = 1,
                minimal_length_password = 8,
                cant_minimal_letter = 3,
                cant_minimal_capital_letter = 1,
                cant_minimal_number = 2,
                updated = now,
                created = now.AddDays(-1),
                message = "Policy OK"
            };

            Assert.AreEqual(2, dto.count_special_character);
            Assert.AreEqual(1, dto.special_character);
            Assert.AreEqual(8, dto.minimal_length_password);
            Assert.AreEqual("Policy OK", dto.message);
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
                code = 200,
                message = "Success",
                data = "WrappedData"
            };

            Assert.AreEqual(200, dto.code);
            Assert.AreEqual("Success", dto.message);
            Assert.AreEqual("WrappedData", dto.data);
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
                id = 2,
                email = "created@user.com",
                fullname = "Created User",
                number_of_retries = 1,
                status_id = 2,
                last_login = now,
                comment = "Created comment",
                created = now.AddDays(-3),
                updated = now
            };

            Assert.AreEqual(2, dto.id);
            Assert.AreEqual("created@user.com", dto.email);
            Assert.AreEqual("Created User", dto.fullname);
            Assert.AreEqual("Created comment", dto.comment);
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
                id = 99,
                email = "user@test.com",
                fullname = "Test User",
                status = "Active",
                cuitcuil = "20-12345678-9",
                comment = "User comment",
                number_of_retries = 0,
                last_login = now.AddDays(-1),
                created = now.AddDays(-10),
                updated = now,
                role = new List<string> { "Admin", "User" }
            };

            Assert.AreEqual(99, dto.id);
            Assert.AreEqual("user@test.com", dto.email);
            Assert.AreEqual("Test User", dto.fullname);
            Assert.AreEqual("Active", dto.status);
            Assert.AreEqual("20-12345678-9", dto.cuitcuil);
            Assert.AreEqual(2, dto.role.Count);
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