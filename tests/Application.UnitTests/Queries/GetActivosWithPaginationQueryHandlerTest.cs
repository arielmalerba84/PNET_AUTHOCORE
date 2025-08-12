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

namespace PNetauthCoreService.Application.UnitTests.Queries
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
                new Rol { RoleId = 1, Name = "DashboardAccess", Description = "Acceso al panel principal", DateFrom = baseDate, SystemId = 1, CreatedAt = baseDate, IsEnabled = true, IsDeleted = false },
                new Rol { RoleId = 2, Name = "UserAdmin", Description = "Administración de usuarios", DateFrom = baseDate, SystemId = 1, CreatedAt = baseDate, IsEnabled = true, IsDeleted = false },
                new Rol { RoleId = 3, Name = "MonitorReader", Description = "Lectura de métricas", DateFrom = baseDate, SystemId = 2, CreatedAt = baseDate, IsEnabled = true, IsDeleted = false }
            };

            // ❗ CORRECCIÓN CLAVE: usar It.IsAny<Expression<Func<Rol, bool>>>() para que coincida con la expresión del handler
            _rolRepositoryMock
                .Setup(repo => repo.GetAllByAsync(It.IsAny<Expression<Func<Rol, bool>>>()))
                .ReturnsAsync(roles);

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
                Assert.That(first.RoleId, Is.EqualTo(1));
                Assert.That(first.Name, Is.EqualTo("DashboardAccess"));
                Assert.That(first.Description, Is.EqualTo("Acceso al panel principal"));
                Assert.That(first.DateFrom, Is.EqualTo(baseDate));
                Assert.That(first.SystemId, Is.EqualTo(1));
                Assert.That(first.IsEnabled, Is.True);
                Assert.That(first.IsDeleted, Is.False);
            });

            var second = items[1];
            Assert.Multiple(() =>
            {
                Assert.That(second.RoleId, Is.EqualTo(3));  // Ordenado por Name alfabéticamente
                Assert.That(second.Name, Is.EqualTo("MonitorReader"));
                Assert.That(second.Description, Is.EqualTo("Lectura de métricas"));
                Assert.That(second.DateFrom, Is.EqualTo(baseDate));
                Assert.That(second.SystemId, Is.EqualTo(2));
                Assert.That(second.IsEnabled, Is.True);
                Assert.That(second.IsDeleted, Is.False);
            });
        }
    }
}
