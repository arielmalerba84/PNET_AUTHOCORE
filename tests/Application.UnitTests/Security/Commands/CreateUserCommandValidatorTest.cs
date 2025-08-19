using FluentValidation.TestHelper;
using NUnit.Framework;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using System.Collections.Generic;

namespace PNetAuthCoreService.Tests.Validators
{
    [TestFixture]
    public class CreateUserCommandValidatorTests
    {
        private CreateUserCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new CreateUserCommandValidator();
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new CreateUserCommand { Email = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new CreateUserCommand { Email = "invalid-email" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Have_Error_When_FullName_Is_Empty()
        {
            var command = new CreateUserCommand { FullName = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.FullName);
        }

        [Test]
        public void Should_Have_Error_When_Password_Is_Empty_For_ExternalUser()
        {
            var command = new CreateUserCommand
            {
                IsInternal = false,
                Password = ""
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Test]
        public void Should_Not_Have_Error_For_Valid_ExternalUser()
        {
            var command = new CreateUserCommand
            {
                Email = "user@example.com",
                FullName = "John Doe",
                IsInternal = false,
                Password = "Abc123!@#X", // 10 caracteres, cumple todas las reglas
                StatusId = 2,
                OrganizationId = 1,
                SendPasswordByEmail = 1,
                Roles = new List<SecmanRol> { new SecmanRol { Id = 1, Name = "Admin" } }
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public void Should_Have_Error_When_Roles_Is_Empty()
        {
            var command = new CreateUserCommand
            {
                Roles = new List<SecmanRol>()
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Roles);
        }

        [Test]
        public void Should_Have_Error_When_StatusId_Is_Not_2()
        {
            var command = new CreateUserCommand { StatusId = 1 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.StatusId);
        }

        [Test]
        public void Should_Have_Error_When_OrganizationId_Is_Not_1()
        {
            var command = new CreateUserCommand { OrganizationId = 2 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.OrganizationId);
        }

        [Test]
        public void Should_Have_Error_When_Password_DoesNot_Meet_Complexity()
        {
            var command = new CreateUserCommand
            {
                IsInternal = false,
                Password = "abcdefg123" // No mayúsculas y solo 1 especial
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }
    }
}