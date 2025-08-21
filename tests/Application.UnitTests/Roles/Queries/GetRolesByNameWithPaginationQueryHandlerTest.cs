using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Roles.Queries
{
    [TestFixture]
    public class GetRolByNameWithPaginationQueryHandlerTest
    {
        private Mock<IRolRepository> _rolRepositoryMock;
        private GetRolByNameWithPaginationQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _rolRepositoryMock = new Mock<IRolRepository>();

            _handler = new GetRolByNameWithPaginationQueryHandler(
                _rolRepositoryMock.Object,
                null! // unitOfWork no se usa para el test
            );
        }

        [Test]
        public async Task Handle_ShouldReturnFilteredPaginatedList_WhenCalled()
        {
            var now = DateTime.Now;
            var roles = new List<Rol>
            {
<<<<<<< HEAD:tests/Application.UnitTests/Roles/Queries/GetRolesByNameWithPaginationQueryHandlerTest.cs
                new Rol { Id = 1, Name = "DashboardAccess", Description = "Acceso", DateFrom = now, SystemId = 1, CreatedAt = now, IsDeleted = false },
                new Rol { Id = 2, Name = "UserAdmin", Description = "Admin usuarios", DateFrom = now, SystemId = 1, CreatedAt = now, IsDeleted = false },
                new Rol { Id = 3, Name = "MonitorReader", Description = "Métricas", DateFrom = now, SystemId = 2, CreatedAt = now, IsDeleted = false }
=======
                new Rol { Id = 1, Name = "DashboardAccess", Description = "Acceso", DateFrom = now, PNetSystemId = 1, CreatedAt = now, IsDeleted = false },
                new Rol { Id = 2, Name = "UserAdmin", Description = "Admin usuarios", DateFrom = now, PNetSystemId = 1, CreatedAt = now, IsDeleted = false },
                new Rol { Id = 3, Name = "MonitorReader", Description = "Métricas", DateFrom = now, PNetSystemId = 2, CreatedAt = now, IsDeleted = false }
>>>>>>> develop:tests/Application.UnitTests/Queries/GetRolesByNameWithPaginationQueryHandlerTest.cs
            };

            _rolRepositoryMock
                .Setup(r => r.GetAllQueryableByName(It.IsAny<string>()))
                .Returns((string search) =>
                    roles
                        .Where(r => r.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                        .AsQueryable()
                );

            var query = new GetPefilesByNameWithPaginationQuery
            {
                Search = "Admin",
                PageNumber = 1,
                PageSize = 10
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.IsNotNull(result);
            Assert.That(result.TotalCount, Is.EqualTo(1));
            Assert.That(result.Items.Count, Is.EqualTo(1));
            Assert.That(result.Items.First().Name, Does.Contain("Admin"));
        }
    }
}
