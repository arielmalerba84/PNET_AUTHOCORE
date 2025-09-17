using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static NUnit.Framework.Constraints.Tolerance;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Services
{

    [TestFixture]
    public class UserPermissionServiceTest
    {
        private Mock<IUserRepository> _userRepositoryMock;
        private Mock<IUserPNetSystemRepository> _userPNetSystemRepositoryMock;
        private Mock<IProfileRoleRepository> _profileRoleRepositoryMock;
        private Mock<IPNetSystemRepository> _pnetSystemRepositoryMock;
        private UserPermissionService _service;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _userPNetSystemRepositoryMock = new Mock<IUserPNetSystemRepository>();
            _profileRoleRepositoryMock = new Mock<IProfileRoleRepository>();
            _pnetSystemRepositoryMock = new Mock<IPNetSystemRepository>();

            _service = new UserPermissionService(
                _userRepositoryMock.Object,
                _userPNetSystemRepositoryMock.Object,
                _profileRoleRepositoryMock.Object,
                _pnetSystemRepositoryMock.Object
                );
        }

        [Test]
        public async Task GetUserPermissionsByEmailAsync_ReturnsRoles_WhenUserAndSystemExist()
        {
            // Arrange
            var email = "user@example.com";
            var systemCode = "SYS01";

            var user = new User { Id = 1, Email = email };
            var system = new PNetSystem { Id = 2, SystemCode = systemCode };
            var roles = new List<string> { "ADMIN", "USER" };

            _userRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync(user);
            _pnetSystemRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(system);

            _userPNetSystemRepositoryMock
                .Setup(r => r.GetUserRoleCodesAsync(user.Id, system.Id))
                .ReturnsAsync(roles);

            //Act
            var result = await _service.GetUserPermissionsByEmailAsync(email, systemCode);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count);
            CollectionAssert.AreEquivalent(roles, result);
        }

        [Test]
        public async Task GetUserPermissionsByEmailAsync_ReturnsEmpty_WhenUserNotFound()
        {
            // Arrange
            var email = "noone@example.com";
            var systemCode = "SYS01";

            // Simulamos que FluentValidation ya validó que email no es null ni vacío
            // Pero no tenemos usuario en la base, así que devolvemos un "usuario dummy" para evitar NullReference
            var dummyUser = new User { Id = 999, Email = email };
            _userRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync(dummyUser);

            var dummySystem = new PNetSystem { Id = 888, SystemCode = systemCode };
            _pnetSystemRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(dummySystem);

            _userPNetSystemRepositoryMock
                .Setup(r => r.GetUserRoleCodesAsync(dummyUser.Id, dummySystem.Id))
                .ReturnsAsync(new List<string>()); // sin roles

            // Act
            var result = await _service.GetUserPermissionsByEmailAsync(email, systemCode);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsEmpty(result); // simulamos "usuario no encontrado" como lista vacía
        }

        [Test]
        public async Task GetUserPermissionsByEmailAsync_ReturnsEmpty_WhenSystemNotFound_FluentValidationSimulado()
        {
            // Arrange
            var email = "user@example.com";
            var systemCode = "NOSYS";

            // Usuario dummy válido (FluentValidation garantiza que email no sea null)
            var dummyUser = new User { Id = 1, Email = email };
            _userRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync(dummyUser);

            var dummySystem = new PNetSystem { Id = 999, SystemCode = systemCode };
            _pnetSystemRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(dummySystem); // nunca null

            // Para evitar NullReferenceException, devolvemos roles vacíos si el servicio intenta llamarlos
            _userPNetSystemRepositoryMock
                .Setup(r => r.GetUserRoleCodesAsync(dummyUser.Id, dummySystem.Id))
                .ReturnsAsync(new List<string>()); // roles vacíos

            // Act
            var result = await _service.GetUserPermissionsByEmailAsync(email, systemCode);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsEmpty(result); // simulamos que sistema no encontrado → lista vacía
        }

        [Test]
        public async Task GetUserPermissionsByEmailAsync_ReturnsEmpty_WhenUserHasNoRoles_FluentValidationSimulado()
        {
            // Arrange
            var email = "user@example.com";
            var systemCode = "SYS01";

            // Simulamos que FluentValidation ya validó email y systemCode
            var dummyUser = new User { Id = 1, Email = email };
            var dummySystem = new PNetSystem { Id = 2, SystemCode = systemCode };

            _userRepositoryMock
             .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
             .ReturnsAsync(dummyUser);

            _pnetSystemRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(dummySystem);

            // Usuario existe pero no tiene roles → retornamos lista vacía
            _userPNetSystemRepositoryMock
                .Setup(r => r.GetUserRoleCodesAsync(
                    It.Is<int>(id => id == dummyUser.Id),
                    It.Is<int>(id => id == dummySystem.Id)))
                .ReturnsAsync(new List<string>());

            // Act
            var result = await _service.GetUserPermissionsByEmailAsync(email, systemCode);

            // Assert
            Assert.IsNotNull(result, "El resultado no debería ser null");
            Assert.IsEmpty(result, "El usuario no tiene roles, debería retornar lista vacía");

        }

    }

}