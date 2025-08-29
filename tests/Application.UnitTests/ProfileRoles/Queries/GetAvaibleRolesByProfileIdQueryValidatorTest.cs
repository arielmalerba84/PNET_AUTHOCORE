using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.ProfileRoles.Queries
{
    [TestFixture]
    public class GetAvaibleRolesByProfileIdQueryValidatorTest
    {
        private Mock<IPerfilRepository> _perfilRepoMock;
        private Mock<IPnetSystemRepository> _systemRepoMock;
        private GetAvaibleRolesByProfileIdQueryValidator _validator;

        [SetUp]
        public void Setup()
        {
            _perfilRepoMock = new Mock<IPerfilRepository>();
            _systemRepoMock = new Mock<IPnetSystemRepository>();

            _validator = new GetAvaibleRolesByProfileIdQueryValidator(
                _perfilRepoMock.Object,
                _systemRepoMock.Object
            );
        }

        [Test]
        public async Task Should_Not_Have_Error_When_Profile_And_System_Exist()
        {
            // Arrange
            _perfilRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Perfil { Id = 1 });
            _systemRepoMock.Setup(r => r.GetByIdAsync(100)).ReturnsAsync(new PnetSystem { Id = 100 });

            var query = new GetAvaibleRolesByProfileIdQuery
            {
                ProfileId = 1,
                SystemId = 100
            };

            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Should_Have_Error_When_Profile_Does_Not_Exist()
        {
            // Arrange
            _perfilRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Perfil?)null);
            _systemRepoMock.Setup(r => r.GetByIdAsync(100)).ReturnsAsync(new PnetSystem { Id = 100 });

            var query = new GetAvaibleRolesByProfileIdQuery
            {
                ProfileId = 1,
                SystemId = 100
            };

            // Act
            var result = await _validator.TestValidateAsync(query);

            //Error esperado en ProfileId
            result.ShouldHaveValidationErrorFor(x => x.ProfileId)
                  .WithErrorMessage("El perfil seleccionado no existe en nuestros registros.");
        }

        [Test]
        public async Task Should_Have_Error_When_System_Does_Not_Exist()
        {
            // Arrange
            _perfilRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Perfil { Id = 1 });
            _systemRepoMock.Setup(r => r.GetByIdAsync(100)).ReturnsAsync((PnetSystem?)null);

            var query = new GetAvaibleRolesByProfileIdQuery
            {
                ProfileId = 1,
                SystemId = 100
            };

            // Act
            var result = await _validator.TestValidateAsync(query);

            // Error esperado en SystemId
            result.ShouldHaveValidationErrorFor(x => x.SystemId)
                  .WithErrorMessage("El sistema seleccionado no existe en nuestros registros.");
        }

        [Test]
        public async Task Should_Have_Error_When_ProfileId_Is_Null()
        {
            var query = new GetAvaibleRolesByProfileIdQuery
            {
                ProfileId = default, // null para int es 0, pero si fuera nullable se puede usar null
                SystemId = 100
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(x => x.ProfileId)
                  .WithErrorMessage("El campo ID es obligatorio");
        }

        [Test]
        public async Task Should_Have_Error_When_SystemId_Is_Empty()
        {
            var query = new GetAvaibleRolesByProfileIdQuery
            {
                ProfileId = 1,
                SystemId = 0 // 0 se interpreta como "vacío" si no es nullable
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(x => x.SystemId)
                  .WithErrorMessage("El campo ID es obligatorio");
        }

        [Test]
        public async Task Should_Have_Error_When_SystemId_Is_Zero()
        {
            var query = new GetAvaibleRolesByProfileIdQuery
            {
                ProfileId = 1,
                SystemId = 0
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(x => x.SystemId)
                  .WithErrorMessage("El ID debe ser mayor a cero.");
        }

    }
}