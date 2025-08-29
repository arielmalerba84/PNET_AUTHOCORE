using MediatR;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile;
using PNetAuthCoreService.Application.ProfileRol.Commands.DeleteProfileRole;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetRolesByProfileId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.FunctionalTests.Controllers
{
    public class PerfilRolControllerTest
    {
        private Mock<ISender> _senderMock;
        private ProfileRolController _controller;

        [SetUp]
        public void SetUp()
        {
            _senderMock = new Mock<ISender>();
            _controller = new ProfileRolController();
        }

        [Test]
        public async Task GetRolesByProfileId_ShouldReturnResultResponse()
        {
            //Arrange
            var query = new GetRolesByProfileIdQuery { ProfileId = 1 };
            var expected = new ResultResponse<RolesByProfileDto>
            {
                Success = true,
                Data = new RolesByProfileDto
                {
                    Perfil = new PerfilResumenDto { Id = 1, Name = "PerfilTest" }
                }
            };

            _senderMock.Setup(s => s.Send(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            //Act
            var result = await _controller.GetRolesByProfileId(_senderMock.Object, query);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.Perfil.Id);
            Assert.AreEqual("PerfilTest", result.Data.Perfil.Name);
            _senderMock.Verify(s => s.Send(query, It.IsAny<CancellationToken>()), Times.Once());
        }

        [Test]
        public async Task GetAvailableRolesByProfileId_ShouldReturnAvailableRoles()
        {
            var query = new GetAvaibleRolesByProfileIdQuery { ProfileId = 1 };

            var expected = new ResultResponse<AvailableRolesByPerfilDto>
            {
                Success = true,
                Data = new AvailableRolesByPerfilDto
                {
                    Roles = new List<RolResumenDto>
                {
                    new RolResumenDto { Id =10, Name = "Rol Disponible 1"},
                    new RolResumenDto { Id = 20, Name = "Rol Disponible 2" }

                }
                }
            };

            _senderMock.Setup(s => s.Send(query, It.IsAny<CancellationToken>()))
             .ReturnsAsync(expected);

            //Act
            var result = await _controller.GetAvailableRolesByProfileId(_senderMock.Object, query);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Roles.Count);
            Assert.AreEqual("Rol Disponible 1", result.Data.Roles[0].Name);
            Assert.AreEqual(20, result.Data.Roles[1].Id);
        }

        [Test]
        public async Task AddManyRolesToProfile_ShouldReturnInsertedRoles()
        {
            // Arrange
            var command = new AddManyRolesToProfileCommand
            {
                ProfileId = 1,
                RoleId = new List<int> { 10, 20 }
            };

            var expected = new ResultResponse<List<PerfilRolDto>>
            {
                Success = true,
                Data = new List<PerfilRolDto>
                {
                    new PerfilRolDto { Id = 1, ProfileId = 1, RoleId = 10, IsDeleted = false },
                    new PerfilRolDto { Id = 2, ProfileId = 1, RoleId = 20, IsDeleted = false }
                }
            };

            _senderMock
                .Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);   
            
            //Act
            var result = await _controller.AddManyRolesToProfile(_senderMock.Object, command);  

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            Assert.AreEqual(10, result.Data[0].RoleId);
            Assert.AreEqual(20, result.Data[1].RoleId);

            _senderMock.Verify( s=> s.Send(command,It.IsAny<CancellationToken>()),Times.Once);
        }

        [Test]
        public async Task DeleteRolProfile_ShouldReturnDeletedPerfilRol()
        {
            // Arrange
            var command = new DeleteProfileRoleCommand
            {
                ProfileId = 1,
                RoleId = 10
            };

            var expected = new ResultResponse<PerfilRolDto>
            {
                Success = true,
                Data = new PerfilRolDto
                {
                    Id = 100,
                    ProfileId = 1,
                    RoleId = 10,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = true
                }
            };

            _senderMock
                .Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _controller.DeleteRolProfile(_senderMock.Object, command);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.ProfileId);
            Assert.AreEqual(10, result.Data.RoleId);
            Assert.IsTrue(result.Data.IsDeleted);

            // Verificamos que el controller haya llamado al sender una sola vez
            _senderMock.Verify(s => s.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
