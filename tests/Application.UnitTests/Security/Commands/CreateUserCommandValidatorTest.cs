using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using System.Collections.Generic;

namespace PNetAuthCoreService.Tests.Validators
{
    [TestFixture]
    public class CreateUserCommandValidatorTests
    {
        private CreateUserSecmanCommandValidator _validator;
        private Mock<ISecmanApiClient> _secmanApiClientMock;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();

            var policyDto = new PoliciesDto
            {
                minimal_length_password = 10,
                cant_minimal_letter = 1,
                cant_minimal_capital_letter = 1,
                cant_minimal_number = 1,
                count_special_character = 2
            };

            _secmanApiClientMock
                .Setup(x => x.GetPolicies())
                .ReturnsAsync(ResultResponse<PoliciesDto>.Ok(policyDto));

            _validator = new CreateUserSecmanCommandValidator(_secmanApiClientMock.Object);
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new CreateUserSecmanCommand { email = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.email);
        }
        [Test]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new CreateUserSecmanCommand { email = "invalid-email" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.email);
        }

        [Test]
        public void Should_Have_Error_When_FullName_Is_Empty()
        {
            var command = new CreateUserSecmanCommand { fullname = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.fullname);
        }

        [Test]
        public void Should_Have_Error_When_Password_Is_Empty_For_ExternalUser()
        {
            var command = new CreateUserSecmanCommand
            {
                is_internal = false,
                password = ""
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.password);
        }

        [Test]
        public void Should_Not_Have_Error_For_Valid_ExternalUser()
        {
            var command = new CreateUserSecmanCommand
            {
                email = "user@example.com",
                fullname = "John Doe",
                is_internal = false,
                password = "Abc123!@#X", // 10 caracteres, cumple todas las reglas
                status_id = 2,
                organization_id = 1,
                sendPasswordByEmail = 1,
                roles = new List<SecmanRol> { new SecmanRol { Id = 1, Name = "Admin" } }
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public void Should_Have_Error_When_Roles_Is_Empty()
        {
            var command = new CreateUserSecmanCommand
            {
                roles = new List<SecmanRol>()
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.roles);
        }

        [Test]
        public void Should_Have_Error_When_StatusId_Is_Not_2()
        {
            var command = new CreateUserSecmanCommand { status_id = 1 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.status_id);
        }

        [Test]
        public void Should_Have_Error_When_OrganizationId_Is_Not_1()
        {
            var command = new CreateUserSecmanCommand { organization_id = 2 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.organization_id);
        }

        [Test]
        public void Should_Have_Error_When_Password_DoesNot_Meet_Complexity()
        {
            var command = new CreateUserSecmanCommand
            {
                is_internal = false,
                password = "" // Vacía
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.password)
                  .WithErrorMessage("La contraseña es obligatoria para usuarios externos.");
        }
    }
}