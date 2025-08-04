using Moq;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil;
using PNetAuthCoreService.Application.Role.Queries.GetOneRole;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.FunctionalTests.Profile.Queries
{
    public class GetOnePerfilByIdQueryValidatorTest
    {
        private Mock<IPerfilRepository> _perfilRepositoryMock = null!;
        private GetOnePerfilByIdQueryValidator _validator = null!;

        [SetUp]
        public void Setup()
        {
            _perfilRepositoryMock = new Mock<IPerfilRepository>();
            _validator = new GetOnePerfilByIdQueryValidator(_perfilRepositoryMock.Object);
        }

        [Test]
        public async Task Validator_Should_Pass_When_ProfileExists()
        {
            // Arrange
            int existingProfileId = 1;
            _perfilRepositoryMock.Setup(r => r.GetByIdAsync(existingProfileId))
                              .ReturnsAsync(new Perfil { ProfileId = existingProfileId });

            var query = new GetOnePerfilById { ProfileId = existingProfileId };

            // Act
            var result = await _validator.ValidateAsync(query);

            // Assert
            Assert.IsTrue(result.IsValid);
        }

        [Test]
        public async Task Validator_Should_Fail_When_ProfileDoesNotExist()
        {
            // Arrange
            int nonExistingProfileId = 99;
            _perfilRepositoryMock.Setup(r => r.GetByIdAsync(nonExistingProfileId))
                              .ReturnsAsync((Perfil)null!);

            var query = new GetOnePerfilById { ProfileId = nonExistingProfileId };

            // Act
            var result = await _validator.ValidateAsync(query);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.ErrorMessage == "El perfil solicitado no existe en nuestros registros."));

        }
    }

}
