using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetAllRoles;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace PNetauthCoreService.Application.UnitTests.Roles.Queries
{
    [TestFixture]
    public class GetActivosWithPaginationQueryHandlerTest
    {
        private Mock<IRolRepository> _rolRepositoryMock;
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private GetActivosWithPaginationQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _rolRepositoryMock = new Mock<IRolRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _handler = new GetActivosWithPaginationQueryHandler(
                _rolRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturnPaginatedListOfRoles_WhenCalled()
        {
            var baseDate = DateTime.Parse("2025-07-29 16:14:08");

            var roles = new List<Rol>
            {
<<<<<<< HEAD:tests/Application.UnitTests/Roles/Queries/GetActivosWithPaginationQueryHandlerTest.cs
                new Rol { Id = 1, Name = "DashboardAccess", Description = "Acceso al panel principal", DateFrom = baseDate, SystemId = 1, CreatedAt = baseDate, IsDeleted = false },
                new Rol { Id = 2, Name = "UserAdmin", Description = "Administración de usuarios", DateFrom = baseDate, SystemId = 1, CreatedAt = baseDate, IsDeleted = false },
                new Rol { Id = 3, Name = "MonitorReader", Description = "Lectura de métricas", DateFrom = baseDate, SystemId = 2, CreatedAt = baseDate, IsDeleted = false }
=======
                new Rol { Id = 1, Name = "DashboardAccess", Description = "Acceso al panel principal", Code = "Code1", DateFrom = baseDate, PNetSystemId = 1, CreatedAt = baseDate, IsDeleted = false },
                new Rol { Id = 2, Name = "UserAdmin", Description = "Administración de usuarios", Code = "Code2", DateFrom = baseDate, PNetSystemId = 1, CreatedAt = baseDate, IsDeleted = false },
                new Rol { Id = 3, Name = "MonitorReader", Description = "Lectura de métricas", Code = "Code3", DateFrom = baseDate, PNetSystemId = 2, CreatedAt = baseDate, IsDeleted = false }
>>>>>>> develop:tests/Application.UnitTests/Queries/GetActivosWithPaginationQueryHandlerTest.cs
            };

   
            _rolRepositoryMock
<<<<<<< HEAD:tests/Application.UnitTests/Roles/Queries/GetActivosWithPaginationQueryHandlerTest.cs
                 .Setup(repo => repo.GetAllAsync())
                 .ReturnsAsync(roles);

=======
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(roles);
>>>>>>> develop:tests/Application.UnitTests/Queries/GetActivosWithPaginationQueryHandlerTest.cs

            var query = new GetActivosWithPaginationQuery
            {
                PageNumber = 1,
                PageSize = 2
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.IsNotNull(result);
            Assert.That(result.TotalCount, Is.EqualTo(3));

            var items = result.Items.ToList();
            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items.All(x => x is RolDto), Is.True);

            var first = items[0];
            Assert.Multiple(() =>
            {
                Assert.That(first.Id, Is.EqualTo(1));
                Assert.That(first.Name, Is.EqualTo("DashboardAccess"));
                Assert.That(first.Description, Is.EqualTo("Acceso al panel principal"));
                Assert.That(first.Code, Is.EqualTo("Code1"));
                Assert.That(first.DateFrom, Is.EqualTo(baseDate));
<<<<<<< HEAD:tests/Application.UnitTests/Roles/Queries/GetActivosWithPaginationQueryHandlerTest.cs
                Assert.That(first.SystemId, Is.EqualTo(1));
                //Assert.That(first.IsEnabled, Is.True);
=======
                Assert.That(first.PNetSystemId, Is.EqualTo(1));
>>>>>>> develop:tests/Application.UnitTests/Queries/GetActivosWithPaginationQueryHandlerTest.cs
                Assert.That(first.IsDeleted, Is.False);
            });

            var second = items[1];
            Assert.Multiple(() =>
            {
                Assert.That(second.Id, Is.EqualTo(3));  // Ordenado por Name alfabéticamente
                Assert.That(second.Name, Is.EqualTo("MonitorReader"));
                Assert.That(second.Description, Is.EqualTo("Lectura de métricas"));
                Assert.That(second.Code, Is.EqualTo("Code3"));
                Assert.That(second.DateFrom, Is.EqualTo(baseDate));
<<<<<<< HEAD:tests/Application.UnitTests/Roles/Queries/GetActivosWithPaginationQueryHandlerTest.cs
                Assert.That(second.SystemId, Is.EqualTo(2));
                //Assert.That(second.IsEnabled, Is.True);
=======
                Assert.That(second.PNetSystemId, Is.EqualTo(2));
>>>>>>> develop:tests/Application.UnitTests/Queries/GetActivosWithPaginationQueryHandlerTest.cs
                Assert.That(second.IsDeleted, Is.False);
            });
        }
    }
}
