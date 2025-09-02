using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Commands.DeleteProfileRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.ProfileRoles.Commands
{
    public class DeleteProfileRoleCommandValidatorTest
    { 
   [TestFixture]
    public class DeleteProfileRoleCommandValidatorTests
    {
        private DeleteProfileRoleCommandValidator _validator;
        private Mock<IProfileRoleRepository> _repoMock;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IProfileRoleRepository>();
            _repoMock.Setup(r => r.ExistsAsync(1, 10)).ReturnsAsync(true);

            _validator = new DeleteProfileRoleCommandValidator(_repoMock.Object);
        }

        [Test]
        public async Task Should_Not_Have_Error_For_Valid_Command()
        {
            var command = new DeleteProfileRoleCommand { ProfileId = 1, RoleId = 10 };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Should_Have_Error_When_ProfileId_Is_Zero()
        {
            var command = new DeleteProfileRoleCommand { ProfileId = 0, RoleId = 10 };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x.ProfileId);
        }

        [Test]
        public async Task Should_Have_Error_When_RoleId_Is_Zero()
        {
            var command = new DeleteProfileRoleCommand { ProfileId = 1, RoleId = 0 };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x.RoleId);
        }

        [Test]
        public async Task Should_Have_Error_When_Combination_Does_Not_Exist()
        {
            _repoMock.Setup(r => r.ExistsAsync(1, 10)).ReturnsAsync(false);

            var command = new DeleteProfileRoleCommand { ProfileId = 1, RoleId = 10 };
            var result = await _validator.TestValidateAsync(command);
            result.ShouldHaveValidationErrorFor(x => x);
        }
    }
}
}
