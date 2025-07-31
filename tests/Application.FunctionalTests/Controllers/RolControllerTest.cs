using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.AuthCore.Commands.CreateRol;
using PNetAuthCoreService.Application.AuthCore.Commands.DeleteRol;
using PNetAuthCoreService.Application.AuthCore.Commands.UdpdateRol;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.AuthCore.Queries.GetAllRoles;
using PNetAuthCoreService.Application.AuthCore.Queries.GetOneRole;
using PNetAuthCoreService.Application.AuthCore.Queries.GetRolByName;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.UnitTests.Controllers
{
    public class RolControllerTest
    {
        private Mock<ISender> _mediatorMock = null!;
        private RolController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _mediatorMock = new Mock<ISender>();
            _controller = new RolController();
        }

        [Test]
        public async Task GetRolById_ReturnsRol_WhenExists()
        {
            // Arrange
            var rolId = 2;
            var rolDto = new RolDto
            {
                RoleId = rolId,
                Name = "UserAdmin",
                Description = "Administración de usuarios",
                SystemId = 1,
                IsEnabled = true,
                IsDeleted = false
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOneRolById>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<RolDto>.Ok(rolDto));

            // Act
            var result = await _controller.GetRolById(_mediatorMock.Object, new GetOneRolById { RolId = rolId });

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(rolDto.RoleId, result.Data.RoleId);
            Assert.AreEqual("UserAdmin", result.Data.Name);
        }

        [Test]
        public async Task GetRolesByName_ReturnsPaginatedList()
        {
            // Arrange
            var roles = new List<RolDto>
            {
                new RolDto { RoleId = 1, Name = "DashboardAccess", SystemId = 1, IsEnabled = true, IsDeleted = false },
                new RolDto { RoleId = 2, Name = "AdminDashboard", SystemId = 1, IsEnabled = true, IsDeleted = false }
            };

            var paginatedList = new PaginatedList<RolDto>(roles, roles.Count, pageNumber: 1, pageSize: 10);

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetRolesByNameWithPaginationQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedList);

            var query = new GetRolesByNameWithPaginationQuery
            {
                Search = "Dashboard",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _controller.GetRolesByName(_mediatorMock.Object, query);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Items.Count);
            Assert.AreEqual("DashboardAccess", result.Items.First().Name);
        }

        [Test]
        public async Task GetAllRoles_ShouldReturnPaginatedData()
        {
            // Arrange
            var roles = new List<RolDto>
            {
                new RolDto { RoleId = 1, Name = "DashboardAccess", SystemId = 1, IsEnabled = true, IsDeleted = false },
                new RolDto { RoleId = 2, Name = "AdminDashboard", SystemId = 1, IsEnabled = true, IsDeleted = false }
            };

            var paginatedList = new PaginatedList<RolDto>(roles, roles.Count, 1, 10);

            _mediatorMock
                .Setup(x => x.Send(It.IsAny<GetAllRolesWithPaginationQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedList);

            var query = new GetAllRolesWithPaginationQuery
            {
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _controller.GetAllRoles(_mediatorMock.Object, query);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Items.Count);
            Assert.AreEqual("DashboardAccess", result.Items.First().Name);
        }

        [Test]
        public async Task CreateRol_ShouldReturnCreatedRol()
        {
            // Arrange
            var createCommand = new CreateRolCommand
            {
                Name = "DashboardAccess",
                Description = "Acceso al panel principal",
                SystemId = 1,
                DateFrom = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                IsEnabled = true,
                IsDeleted = false
            };

            var createdRolDto = new RolDto
            {
                RoleId = 1,  // Id generado simulado
                Name = createCommand.Name,
                Description = createCommand.Description,
                SystemId = createCommand.SystemId,
                DateFrom = createCommand.DateFrom,
                CreatedAt = createCommand.CreatedAt,
                IsEnabled = createCommand.IsEnabled,
                IsDeleted = createCommand.IsDeleted
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<CreateRolCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<RolDto>.Ok(createdRolDto));

            // Act
            var result = await _controller.CreteRol(_mediatorMock.Object, createCommand);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(1, result.Data.RoleId);
            Assert.AreEqual("DashboardAccess", result.Data.Name);
            Assert.AreEqual("Acceso al panel principal", result.Data.Description);
        }

        [Test]
        public async Task UpdateRol_ShouldReturnUpdatedRol()
        {
            // Arrange
            var updateCommand = new UpdateRolCommand
            {
                RolId = 1,
                Name = "DashboardAccess Updated",
                Description = "Acceso al panel principal actualizado",
                SystemId = 1,
                DateFrom = DateTime.UtcNow.AddDays(-10),
                DateTo = null,
                CreatedAt = DateTime.UtcNow.AddMonths(-1),
                UpdateAt = DateTime.UtcNow,
                IsEnabled = true,
                IsDeleted = false
            };

            var updatedRolDto = new RolDto
            {
                RoleId = updateCommand.RolId,
                Name = updateCommand.Name,
                Description = updateCommand.Description,
                SystemId = updateCommand.SystemId,
                DateFrom = updateCommand.DateFrom,
                DateTo = updateCommand.DateTo,
                CreatedAt = updateCommand.CreatedAt,
                UpdateAt = updateCommand.UpdateAt,
                IsEnabled = updateCommand.IsEnabled,
                IsDeleted = updateCommand.IsDeleted
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<UpdateRolCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<RolDto>.Ok(updatedRolDto));

            // Act
            var result = await _controller.UpdateRol(_mediatorMock.Object, updateCommand);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(updateCommand.RolId, result.Data.RoleId);
            Assert.AreEqual("DashboardAccess Updated", result.Data.Name);
            Assert.AreEqual("Acceso al panel principal actualizado", result.Data.Description);
        }

        [Test]
        public async Task DeleteRol_ShouldSetIsDeletedTrue()
        {
            // Arrange
            var rolIdToDelete = 1;

            var rolDtoDeleted = new RolDto
            {
                RoleId = rolIdToDelete,
                Name = "DashboardAccess",
                SystemId = 1,
                IsEnabled = false,   // debe quedar false tras borrado lógico
                IsDeleted = true     // debe quedar true tras borrado lógico
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<DeleteRolCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<RolDto>.Ok(rolDtoDeleted));

            var deleteCommand = new DeleteRolCommand
            {
                RolId = rolIdToDelete
            };

            // Act
            var result = await _controller.Delete(_mediatorMock.Object, deleteCommand);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(rolIdToDelete, result.Data.RoleId);
            Assert.IsTrue(result.Data.IsDeleted);
            Assert.IsFalse(result.Data.IsEnabled);
        }


    }
}
