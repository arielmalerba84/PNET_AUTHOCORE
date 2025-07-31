using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.AuthCore.Dto;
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
    }
}
