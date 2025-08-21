using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Profile.Queries
{
    [TestFixture]
    public class GetPerfilesByNameWithPaginationQueryHandlerTest
    {
        private Mock<IPerfilRepository> _perfilRepositoryMock;
        private GetPerfilesByNameWithPaginationHandler _handler;

        [SetUp]
        public void Setup()
        {
            _perfilRepositoryMock = new Mock<IPerfilRepository>();
            _handler = new GetPerfilesByNameWithPaginationHandler(_perfilRepositoryMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnFilteredPaginatedList_WhenCalled()
        {
            var now = DateTime.Now;
            var perfiles = new List<Perfil>
            {
<<<<<<< HEAD:tests/Application.UnitTests/Profile/Queries/GetPerfilesByNameWithPaginationQueryHandlerTest.cs
                new Perfil { Id = 1, Name = "DashboardAccess", Description = "Acceso", DateFrom = now, SystemId = 1,IsDeleted = false },
                new Perfil { Id = 2, Name = "UserAdmin", Description = "Admin usuarios", DateFrom = now, SystemId = 1, CreatedAt = now, IsDeleted = false },
                new Perfil { Id = 3, Name = "MonitorReader", Description = "Métricas", DateFrom = now, SystemId = 2, CreatedAt = now, IsDeleted = false }
=======
                new Perfil { Id = 1, Name = "DashboardAccess", Description = "Acceso", DateFrom = now, PNetSystemId = 1, CreatedAt = now, IsDeleted = false },
                new Perfil { Id = 2, Name = "UserAdmin", Description = "Admin usuarios", DateFrom = now, PNetSystemId = 1, CreatedAt = now, IsDeleted = false },
                new Perfil { Id = 3, Name = "MonitorReader", Description = "Métricas", DateFrom = now, PNetSystemId = 2, CreatedAt = now, IsDeleted = false }
>>>>>>> develop:tests/Application.FunctionalTests/Profile/Queries/GetPerfilesByNameWithPaginationQueryHandlerTest.cs
            };

            _perfilRepositoryMock
                .Setup(r => r.GetAllQueryableByName(It.IsAny<string>()))
                .Returns((string search) =>
                    perfiles
                        .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                        .AsQueryable()
                );

            var query = new GetPerfilesByNameWithPaginationQuery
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
