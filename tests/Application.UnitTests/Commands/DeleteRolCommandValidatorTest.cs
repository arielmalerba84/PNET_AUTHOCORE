using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.AuthCore.Commands.DeleteRol;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Tests.AuthCore.Validators
{
    [TestFixture]
    public class DeleteRolCommandValidatorTest
    {
        private DeleteRolCommandValidator _validator = null!;
        private Mock<IRolRepository> _mockRolRepository = null!;

        [SetUp]
        public void Setup()
        {
            _mockRolRepository = new Mock<IRolRepository>();

            // Aquí puedes configurar el mock para que devuelva algo o no
            _mockRolRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int id) => id == 1 ? new Rol() : null);

            _validator = new DeleteRolCommandValidator(_mockRolRepository.Object);
        }

        [Test]
        public async Task Should_Have_Error_When_RolId_Is_Empty()
        {
            var command = new DeleteRolCommand { RolId = 0 };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.RolId)
                .WithErrorMessage("El campo ID es obligatorio");
        }

        [Test]
        public async Task Should_Have_Error_When_RolId_Is_Less_Than_Or_Equal_To_Zero()
        {
            var command = new DeleteRolCommand { RolId = -5 };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.RolId)
                .WithErrorMessage("El ID debe ser mayor a cero.");
        }

        [Test]
        public async Task Should_Have_Error_When_RolId_Does_Not_Exist()
        {
            var command = new DeleteRolCommand { RolId = 999 }; // Rol inexistente

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.RolId)
                .WithErrorMessage("El rol no existe.");
        }

        [Test]
        public async Task Should_Not_Have_Error_When_RolId_Is_Valid()
        {
            var command = new DeleteRolCommand { RolId = 1 };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
