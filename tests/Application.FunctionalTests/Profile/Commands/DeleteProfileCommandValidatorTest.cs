using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Profile.Commands.DeleteProfile;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Tests.AuthCore.Validators
{
    [TestFixture]
    public class DeleteProfileCommandValidatorTest
    {
        private DeleteProfileCommandValidator _validator = null!;
        private Mock<IPerfilRepository> _mockPerfilRepository = null!;

        [SetUp]
        public void Setup()
        {
            _mockPerfilRepository = new Mock<IPerfilRepository>();

            // Devuelve un perfil válido si el ID es 1, si no, null
            _mockPerfilRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int id) => id == 1 ? new Perfil() : null);

            _validator = new DeleteProfileCommandValidator(_mockPerfilRepository.Object);
        }

        [Test]
        public async Task Should_Have_Error_When_ProfileId_Is_Empty()
        {
            var command = new DeleteProfileCommand { ProfileId = 0 };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.ProfileId)
                .WithErrorMessage("El campo ID es obligatorio");
        }

        [Test]
        public async Task Should_Have_Error_When_ProfileId_Is_Less_Than_Or_Equal_To_Zero()
        {
            var command = new DeleteProfileCommand { ProfileId = -10 };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.ProfileId)
                .WithErrorMessage("El ID debe ser mayor a cero.");
        }

        [Test]
        public async Task Should_Have_Error_When_ProfileId_Does_Not_Exist()
        {
            var command = new DeleteProfileCommand { ProfileId = 999 }; // Inexistente

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.ProfileId)
                .WithErrorMessage("El perfil no existe en nuetros registros.");
        }

        [Test]
        public async Task Should_Not_Have_Error_When_ProfileId_Is_Valid()
        {
            var command = new DeleteProfileCommand { ProfileId = 1 };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
