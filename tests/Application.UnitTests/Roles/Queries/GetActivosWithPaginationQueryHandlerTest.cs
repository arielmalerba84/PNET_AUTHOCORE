using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetAllRoles;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Roles.Queries
{
    [TestFixture]
    public class GetActivosWithPaginationQueryHandlerTest
    {
        private Mock<IRolRepository> _rolRepositoryMock;
        private Mock<IProfileRoleRepository> _profileRoleRepository;
        private GetActivosWithPaginationQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _rolRepositoryMock = new Mock<IRolRepository>();
            _profileRoleRepository = new Mock<IProfileRoleRepository>();

            _handler = new GetActivosWithPaginationQueryHandler(
                _rolRepositoryMock.Object,
                _profileRoleRepository.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturnPaginatedListOfRoles_WhenCalled()
        {

            var baseDate = DateTime.Parse("2025-07-29 16:14:08");

            var roles = new List<Rol>
            {
                new Rol { Id = 1, Name = "DashboardAccess", Description = "Acceso al panel principal", Code = "Code1", DateFrom = baseDate, PNetSystemId = 1, CreatedAt = baseDate, IsDeleted = false },
                new Rol { Id = 2, Name = "UserAdmin", Description = "Administración de usuarios", Code = "Code2", DateFrom = baseDate, PNetSystemId = 1, CreatedAt = baseDate, IsDeleted = false },
                new Rol { Id = 3, Name = "MonitorReader", Description = "Lectura de métricas", Code = "Code3", DateFrom = baseDate, PNetSystemId = 2, CreatedAt = baseDate, IsDeleted = false }
            };

            var profileRoles = new List<PerfilRol>
            {
                new PerfilRol { Id = 1, ProfileId = 1, RoleId = 1, IsDeleted = false },
                new PerfilRol { Id = 2, ProfileId = 1, RoleId = 2, IsDeleted = false },
                new PerfilRol { Id = 3, ProfileId = 2, RoleId = 3, IsDeleted = false }
            };

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            using var context = new ApplicationDbContext(options, httpContextAccessorMock.Object);

            // Seed data
            context.Roles.AddRange(roles);
            context.PerfilRoles.AddRange(profileRoles);
            context.SaveChanges();

            var rolRepositoryMock = new Mock<IRolRepository>();
            var profileRoleRepositoryMock = new Mock<IProfileRoleRepository>();

            var query = new GetActivosWithPaginationQuery
            {
                PageNumber = 1,
                PageSize = 2
            };

            // Act
            var handler = new GetActivosWithPaginationQueryHandler(
                     new RolRepository(context),
                     new ProfileRoleRepository(context)
                 );
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.TotalCount, Is.EqualTo(3));

            var items = result.Items.ToList();
            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items.All(x => x is RolDto), Is.True);

            var first = items[0];
            Assert.That(first.Name, Is.EqualTo("DashboardAccess"));

            var second = items[1];
            Assert.That(second.Name, Is.EqualTo("MonitorReader")); // ordenado por Name
        }


    }
}
