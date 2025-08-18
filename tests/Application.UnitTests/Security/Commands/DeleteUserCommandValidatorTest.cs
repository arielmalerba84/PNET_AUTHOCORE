using FluentValidation.TestHelper;
using NUnit.Framework;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;

namespace PNetAuthCoreService.Tests.Validators
{
    [TestFixture]
    public class DeleteUserCommandValidatorTests
    {
        private DeleteUserCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new DeleteUserCommandValidator();
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new DeleteUserCommand { Email = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new DeleteUserCommand { Email = "invalid-email" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Not_Have_Error_When_Email_Is_Valid()
        {
            var command = new DeleteUserCommand { Email = "user@example.com" };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(x => x.Email);
        }
    }
}
