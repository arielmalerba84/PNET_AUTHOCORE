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
            var command = new LoginCommand { email = "", password = "Abc123!@#", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.email);
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new LoginCommand { email = "invalid-email", password = "Abc123!@#", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.email);
        }

        [Test]
        public void Should_Have_Error_When_Password_Is_Empty()
        {
            var command = new LoginCommand { email = "user@example.com", password = "", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.password);
        }

        [Test]
        public void Should_Not_Have_Error_When_Password_Is_Not_Empty()
        {
            var command = new LoginCommand { email = "user@example.com", password = "Abc123!", app_name = "MyApp" };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(x => x.password);
        }


        [Test]
        public void Should_Have_Error_When_AppName_Is_Empty()
        {
            var command = new LoginCommand { email = "user@example.com", password = "Abc123!@#", app_name = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.app_name);
        }

        [Test]
        public void Should_Have_Error_When_AppName_Is_Too_Long()
        {
            var command = new LoginCommand
            {
                email = "user@example.com",
                password = "Abc123!@#",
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
                email = "user@example.com",
                password = "Abc123!!@@", // cumple todas las reglas
                app_name = "ValidApp"
            };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
