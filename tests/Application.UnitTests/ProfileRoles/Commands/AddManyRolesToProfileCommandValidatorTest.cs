using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.ProfileRoles.Commands
{
    [TestFixture]
    public class AddManyRolesToProfileCommandValidatorTest
    {
        private AddManyRolesToProfileCommandValidator _validator;
        private Mock<IProfileRoleRepository> _profileRoleRepoMock;
        private Mock<IPerfilRepository> _perfilRepoMock;
        private Mock<IRolRepository> _rolRepoMock;

    [SetUp]
    public void Setup()
    {
        _profileRoleRepoMock = new Mock<IProfileRoleRepository>();
        _perfilRepoMock = new Mock<IPerfilRepository>();
        _rolRepoMock = new Mock<IRolRepository>();

        // Perfil válido
        _perfilRepoMock.Setup(r => r.GetByIdAsNoTrackingAsync(It.IsAny<int>()))
            .ReturnsAsync(new Perfil { Id = 1, IsDeleted = false, PNetSystemId = 100 });

        // Roles válidos
        _rolRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Rol>
            {
                    new Rol { Id = 10, IsDeleted = false, PNetSystemId = 100 },
                    new Rol { Id = 20, IsDeleted = false, PNetSystemId = 100 }
            });

        // Combinaciones inexistentes
        _profileRoleRepoMock.Setup(r => r.ExistsAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(false);

        _validator = new AddManyRolesToProfileCommandValidator(
            _profileRoleRepoMock.Object,
            _rolRepoMock.Object,
            _perfilRepoMock.Object
        );
    }

    [Test]
    public async Task Should_Not_Have_Error_For_Valid_Command()
    {
            var command = new AddManyRolesToProfileCommand
            {
                ProfileId = 1,
                RoleId = new List<int> { 10, 20 }
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

    [Test]
    public async Task Should_Have_Error_When_ProfileId_Is_Zero()
    {
        var command = new AddManyRolesToProfileCommand { ProfileId = 0 };
        var result = await _validator.TestValidateAsync(command);
        result.ShouldHaveValidationErrorFor(x => x.ProfileId);
    }

    [Test]
    public async Task Should_Have_Error_When_ProfileId_Is_Negative()
    {
           
        var command = new AddManyRolesToProfileCommand { ProfileId = -5 };
        var result = await _validator.TestValidateAsync(command);
        result.ShouldHaveValidationErrorFor(x => x.ProfileId);
    }

    [Test]
    public async Task Should_Have_Error_When_RoleId_List_Is_Empty()
    {
       
         var command = new AddManyRolesToProfileCommand { ProfileId = 1, RoleId = new List<int>() };
         var result = await _validator.TestValidateAsync(command);
         result.ShouldHaveValidationErrorFor(x => x.RoleId);
    }

        [Test]
    public async Task Should_Have_Error_When_RoleId_Contains_Duplicates()
    {
        var command = new AddManyRolesToProfileCommand
        {
            ProfileId = 1,
            RoleId = new List<int> { 10, 10 }
        };

        var result = await _validator.TestValidateAsync(command);
        result.ShouldHaveValidationErrorFor(x => x.RoleId);
    }

    [Test]
    public async Task Should_Have_Error_When_Combination_Already_Exists()
    {
        _profileRoleRepoMock.Setup(r => r.ExistsAsync(1, 10)).ReturnsAsync(true);

        var command = new AddManyRolesToProfileCommand
        {
            ProfileId = 1,
            RoleId = new List<int> { 10 }
        };

        var result = await _validator.TestValidateAsync(command);
        result.ShouldHaveValidationErrorFor("RoleId[0]");
    }

        [Test]
        public async Task Should_Have_Error_When_Role_Is_Deleted()
        {
            var deletedRole = new Rol { Id = 10, IsDeleted = true, PNetSystemId = 100 };
            var perfil = new Perfil { Id = 1, IsDeleted = false, PNetSystemId = 100 };

            _rolRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(deletedRole);
            _perfilRepoMock.Setup(p => p.GetByIdAsNoTrackingAsync(1)).ReturnsAsync(perfil);
            _profileRoleRepoMock.Setup(r => r.ExistsAsync(1, 10)).ReturnsAsync(false);

            var command = new AddManyRolesToProfileCommand
            {
                ProfileId = 1,
                RoleId = new List<int> { 10 }
            };

            var result = await _validator.TestValidateAsync(command);

            // el error se asigna correctamente a RoleId
            result.ShouldHaveValidationErrorFor(x => x.RoleId)
                  .WithErrorMessage("El rol 10 no existe o está eliminado.");
        }

        [Test]
        public async Task Should_Have_Error_When_Role_System_Does_Not_Match_Profile()
        {
            var mismatchedRole = new Rol { Id = 10, IsDeleted = false, PNetSystemId = 999 };
            var perfil = new Perfil { Id = 1, IsDeleted = false, PNetSystemId = 100 };

            _rolRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(mismatchedRole);
            _perfilRepoMock.Setup(p => p.GetByIdAsNoTrackingAsync(1)).ReturnsAsync(perfil);
            _profileRoleRepoMock.Setup(r => r.ExistsAsync(1, 10)).ReturnsAsync(false);

            var command = new AddManyRolesToProfileCommand
            {
                ProfileId = 1,
                RoleId = new List<int> { 10 }
            };

            var result = await _validator.TestValidateAsync(command);

            // el error se asocia a RoleId y el test lo detecta correctamente
            result.ShouldHaveValidationErrorFor(x => x.RoleId)
                  .WithErrorMessage("El rol 10 no pertenece al sistema del perfil.");
        }
    }
}