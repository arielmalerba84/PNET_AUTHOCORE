using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Domain.Entities;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Tests.Validators
{
    [TestFixture]
    public class LoginCommandValidatorTests
    {
        private Mock<IUserRepository> _userRepositoryMock;
        private Mock<IPNetSystemRepository> _PNetSystemRepositoryMock;
        private Mock<IUserPNetSystemRepository> _userPNetSystemRepositoryMock;
        private LoginCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _PNetSystemRepositoryMock = new Mock<IPNetSystemRepository>();
            _userPNetSystemRepositoryMock = new Mock<IUserPNetSystemRepository>();
            _validator = new LoginCommandValidator(
                    _PNetSystemRepositoryMock.Object,
                    _userRepositoryMock.Object,
                    _userPNetSystemRepositoryMock.Object
                );
        }

        [Test]
        public async Task Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new LoginCommand { email = "", password = "Abc123", systemcode = "SYS1" };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x.email);
        }

        [Test]
        public async Task Should_Have_Error_When_Email_Is_Invalid()
        {
            var command = new LoginCommand { email = "invalid-email", password = "Abc123", systemcode = "SYS1" };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x.email);
        }

        [Test]
        public async Task Should_Have_Error_When_User_Does_Not_Exist()
        {
            // Configuramos el mock para que devuelva null
            _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                               .ReturnsAsync((User?)null);

            var command = new LoginCommand
            {
                email = "user@example.com",
                password = "Abc123",
                systemcode = "SYS1"
            };

            // Ejecutamos la validación
            var result = await _validator.TestValidateAsync(command);

            // Verificamos el error de validación
            result.ShouldHaveValidationErrorFor(x => x.email);
        }

        [Test]
        public async Task Should_Have_Error_When_Password_Is_Empty()
        {
            var command = new LoginCommand { email = "user@example.com", password = "", systemcode = "SYS1" };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x.password);
        }

        [Test]
        public async Task Should_Have_Error_When_SystemCode_Is_Empty()
        {
            var command = new LoginCommand { email = "user@example.com", password = "Abc123", systemcode = "" };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x.systemcode);

        }

        //[Test]
        //public async Task Should_Have_Error_When_User_Not_Belongs_To_System()
        //{
        //    _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
        //              .ReturnsAsync(new User { Id = 1, Email = "user@example.com" });

        //    _PNetSystemRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
        //                             .ReturnsAsync(new PNetSystem { Id = 1, SystemCode = "SYS1" });

        //    _userPNetSystemRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<UserPNetSystemProfile, bool>>>()))
        //                                 .ReturnsAsync((UserPNetSystemProfile?)null);

        //    var command = new LoginCommand { email = "user@example.com", password = "Abc123", systemcode = "SYS1" };

        //    var result = await _validator.TestValidateAsync(command);

        //    // La regla cruzada valida todo el objeto, así que se pasa x => x
        //    result.ShouldHaveValidationErrorFor(x => x);

        //}

        //[Test]
        //public async Task Should_Not_Have_Error_For_Valid_Command()
        //{
        //    _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
        //                       .ReturnsAsync(new User { Id = 1, Email = "user@example.com" });
        //    _PNetSystemRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
        //                             .ReturnsAsync(new PNetSystem { Id = 1, SystemCode = "SYS1" });

        //    _userPNetSystemRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<UserPNetSystemProfile, bool>>>()))
        //                                 .ReturnsAsync(new UserPNetSystemProfile { Id = 1 });

        //    var command = new LoginCommand { email = "user@example.com", password = "Abc123", systemcode = "SYS1" };
        //    var result = await _validator.TestValidateAsync(command);
        //    result.ShouldNotHaveAnyValidationErrors();
        //}
    }
}

