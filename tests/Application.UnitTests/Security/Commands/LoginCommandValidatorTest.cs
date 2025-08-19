using FluentValidation.TestHelper;
using NUnit.Framework;
using PNetAuthCoreService.Application.Security.Commands.Login;

namespace PNetAuthCoreService.Tests.Validators
{
    [TestFixture]
    public class LoginCommandValidatorTests
    {
        private LoginCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new LoginCommandValidator();
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new LoginCommand { Email = "", Password = "Abc123!@#", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new LoginCommand { Email = "invalid-email", Password = "Abc123!@#", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Have_Error_When_Password_Is_Empty()
        {
            var command = new LoginCommand { Email = "user@example.com", Password = "", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Test]
        public void Should_Have_Error_When_Password_Is_Too_Short()
        {
            var command = new LoginCommand { Email = "user@example.com", Password = "Abc123!", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Test]
        public void Should_Have_Error_When_Password_Missing_Requirements()
        {
            var command = new LoginCommand
            {
                Email = "user@example.com",
                Password = "alllowercasepassword", // no mayúscula, número ni especiales
                app_name = "MyApp"
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Test]
        public void Should_Have_Error_When_AppName_Is_Empty()
        {
            var command = new LoginCommand { Email = "user@example.com", Password = "Abc123!@#", app_name = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.app_name);
        }

        [Test]
        public void Should_Have_Error_When_AppName_Is_Too_Long()
        {
            var command = new LoginCommand
            {
                Email = "user@example.com",
                Password = "Abc123!@#",
                app_name = new string('A', 51) // 51 caracteres
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.app_name);
        }

        [Test]
        public void Should_Not_Have_Error_For_Valid_Command()
        {
            var command = new LoginCommand
            {
                Email = "user@example.com",
                Password = "Abc123!!@@", // cumple todas las reglas
                app_name = "ValidApp"
            };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
