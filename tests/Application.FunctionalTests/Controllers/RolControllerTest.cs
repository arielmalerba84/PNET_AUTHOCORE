using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.Role.Commands.CreateRol;
using PNetAuthCoreService.Application.Role.Commands.DeleteRol;
using PNetAuthCoreService.Application.Role.Commands.UdpdateRol;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetAllRoles;
using PNetAuthCoreService.Application.Role.Queries.GetOneRole;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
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
                Id = rolId,
                Name = "UserAdmin",
                Description = "Administración de usuarios",
<<<<<<< HEAD
                SystemId = 1,
                //IsEnabled = true,
=======
                PNetSystemId = 1,
>>>>>>> develop
                IsDeleted = false
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOneRolById>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<RolDto>.Ok(rolDto));

            // Act
            var result = await _controller.GetRolById(_mediatorMock.Object, new GetOneRolById { RolId = rolId });

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(rolDto.Id, result.Data.Id);
            Assert.AreEqual("UserAdmin", result.Data.Name);
        }

        [Test]
        public async Task GetRolesByName_ReturnsPaginatedList()
        {
            // Arrange
            var roles = new List<RolDto>
            {
<<<<<<< HEAD
                new RolDto { Id = 1, Name = "DashboardAccess", SystemId = 1, IsDeleted = false },
                new RolDto { Id = 2, Name = "AdminDashboard", SystemId = 1, IsDeleted = false }
=======
                new RolDto { Id = 1, Name = "DashboardAccess", PNetSystemId = 1, IsDeleted = false },
                new RolDto { Id = 2, Name = "AdminDashboard", PNetSystemId = 1, IsDeleted = false }
>>>>>>> develop
            };

            var paginatedList = new PaginatedList<RolDto>(roles, roles.Count, pageNumber: 1, pageSize: 10);

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetPefilesByNameWithPaginationQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedList);

            var query = new GetPefilesByNameWithPaginationQuery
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
<<<<<<< HEAD
                new RolDto { Id = 1, Name = "DashboardAccess", SystemId = 1, IsDeleted = false },
                new RolDto { Id = 2, Name = "AdminDashboard", SystemId = 1, IsDeleted = false }
=======
                new RolDto { Id = 1, Name = "DashboardAccess", PNetSystemId = 1, IsDeleted = false },
                new RolDto { Id = 2, Name = "AdminDashboard", PNetSystemId = 1, IsDeleted = false }
>>>>>>> develop
            };

            var paginatedList = new PaginatedList<RolDto>(roles, roles.Count, 1, 10);

            _mediatorMock
                .Setup(x => x.Send(It.IsAny<GetActivosWithPaginationQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedList);

            var query = new GetActivosWithPaginationQuery
            {
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _controller.GetAllWithPagination(_mediatorMock.Object, query);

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
                Id = 1,  // Id generado simulado
                Name = createCommand.Name,
                Description = createCommand.Description,
                PNetSystemId = createCommand.SystemId,
                DateFrom = createCommand.DateFrom,
                CreatedAt = createCommand.CreatedAt,
<<<<<<< HEAD
                //IsEnabled = createCommand.IsEnabled,
=======
>>>>>>> develop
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
            Assert.AreEqual(1, result.Data.Id);
            Assert.AreEqual("DashboardAccess", result.Data.Name);
            Assert.AreEqual("Acceso al panel principal", result.Data.Description);
        }

        [Test]
        public async Task UpdateRol_ShouldReturnUpdatedRol()
        {
            // Arrange
            var updateCommand = new UpdateRolCommand
            {
                Id = 1,
                Name = "DashboardAccess Updated",
                Description = "Acceso al panel principal actualizado",
                SystemId = 1,
                //DateFrom = DateTime.UtcNow.AddDays(-10),
                DateTo = null,
               // CreatedAt = DateTime.UtcNow.AddMonths(-1),
               // UpdateAt = DateTime.UtcNow,
                //IsEnabled = true,
               // IsDeleted = false
            };

            var updatedRolDto = new RolDto
            {
<<<<<<< HEAD
                Id = updateCommand.Id,
=======
                Id = updateCommand.RolId,
>>>>>>> develop
                Name = updateCommand.Name,
                Description = updateCommand.Description,
                PNetSystemId = updateCommand.SystemId,
               // DateFrom = updateCommand.DateFrom,
                DateTo = updateCommand.DateTo,
               // CreatedAt = updateCommand.CreatedAt,
               // UpdateAt = updateCommand.UpdateAt,
               // IsEnabled = updateCommand.IsEnabled,
               // IsDeleted = updateCommand.IsDeleted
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
<<<<<<< HEAD
            Assert.AreEqual(updateCommand.Id, result.Data.Id);
=======
            Assert.AreEqual(updateCommand.RolId, result.Data.Id);
>>>>>>> develop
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
                Id = rolIdToDelete,
                Name = "DashboardAccess",
<<<<<<< HEAD
                SystemId = 1,
                //IsEnabled = false,   // debe quedar false tras borrado lógico
=======
                PNetSystemId = 1,
>>>>>>> develop
                IsDeleted = true     // debe quedar true tras borrado lógico
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<DeleteRolCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<RolDto>.Ok(rolDtoDeleted));

            var deleteCommand = new DeleteRolCommand
            {
                Id = rolIdToDelete
            };

            // Act
            var result = await _controller.Delete(_mediatorMock.Object, deleteCommand);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(rolIdToDelete, result.Data.Id);
            Assert.IsTrue(result.Data.IsDeleted);
<<<<<<< HEAD
            //Assert.IsFalse(result.Data.IsEnabled);
=======
>>>>>>> develop
        }


    }
}
