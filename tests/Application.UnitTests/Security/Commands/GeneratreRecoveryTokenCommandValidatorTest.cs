using FluentValidation.TestHelper;
using NUnit.Framework;
using PNetAuthCoreService.Application.Security.Commands.GenerateRecoveryToken;

namespace PNetAuthCoreService.Tests.Validators
{
    [TestFixture]
    public class GenerateRecoveryTokenCommandValidatorTests
    {
        private GenerateRecoveryTokenCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new GenerateRecoveryTokenCommandValidator();
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new GenerateRecoveryTokenCommand { Email = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new GenerateRecoveryTokenCommand { Email = "invalid-email" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Test]
        public void Should_Not_Have_Error_When_Email_Is_Valid()
        {
            var command = new GenerateRecoveryTokenCommand { Email = "user@example.com" };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(x => x.Email);
        }
    }
}
