using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetAllRoles;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using GetActivosWithPaginationQueryHandler = PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles.GetActivosWithPaginationQueryHandler;

namespace PNetauthCoreService.Application.UnitTests.Profile.Queries
{
    [TestFixture]
    public class GetActivosWithPaginationQueryValidatorTest
    {
        private Mock<IPerfilRepository> _perfilRepositoryMock;
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private GetActivosWithPaginationQueryHandler _handler;

        [SetUp]
        public void Setup()
        {

            _perfilRepositoryMock = new Mock<IPerfilRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>(); // No lo usás pero podés dejarlo

            _handler = new GetActivosWithPaginationQueryHandler(_perfilRepositoryMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnPaginatedListOfPerfiles_WhenCalled()
        {
            var baseDate = DateTime.Parse("2025-07-29 16:14:08");

            var perfiles = new List<Perfil>
<<<<<<< HEAD:tests/Application.UnitTests/Profile/Queries/GetActivosWithPaginationQueryValidatorTest.cs
    {
        new Perfil { Id = 1, Name = "AdminProfile", Description = "Perfil administrador", DateFrom = baseDate, SystemId = 1, CreatedAt = baseDate, IsDeleted = false },
        new Perfil { Id = 2, Name = "MonitoreoProfile", Description = "Perfil de monitoreo", DateFrom = baseDate, SystemId = 1, CreatedAt = baseDate , IsDeleted = false },
        new Perfil { Id = 3, Name = "prueba", Description = "probando testing", DateFrom = baseDate, SystemId = 2, CreatedAt = baseDate, IsDeleted = false }
    };

            _perfilRepositoryMock
                  .Setup(repo => repo.GetAllAsync())
                  .ReturnsAsync(perfiles);

=======
                {
                    new Perfil { Id = 1, Name = "AdminProfile", Description = "Perfil administrador", DateFrom = baseDate, PNetSystemId = 1, CreatedAt = baseDate,IsDeleted = false },
                    new Perfil { Id = 2, Name = "MonitoreoProfile", Description = "Perfil de monitoreo", DateFrom = baseDate, PNetSystemId = 1, CreatedAt = baseDate,  IsDeleted = false },
                    new Perfil { Id = 3, Name = "prueba", Description = "probando testing", DateFrom = baseDate, PNetSystemId = 2, CreatedAt = baseDate,  IsDeleted = false }
                };

            _perfilRepositoryMock
                 .Setup(repo => repo.GetAllAsync())
                 .ReturnsAsync(perfiles);
>>>>>>> develop:tests/Application.FunctionalTests/Profile/Queries/GetActivosWithPaginationQueryValidatorTest.cs


            var query = new PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles.GetActivosWithPaginationQuery
            {
                PageNumber = 1,
                PageSize = 2
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.IsNotNull(result);
            Assert.That(result.TotalCount, Is.EqualTo(3));

            var items = result.Items.ToList();
            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items.All(x => x is PerfilDto), Is.True);

            var first = items[0];
            Assert.Multiple(() =>
            {
                Assert.That(first.Id, Is.EqualTo(1));
                Assert.That(first.Name, Is.EqualTo("AdminProfile"));
                Assert.That(first.Description, Is.EqualTo("Perfil administrador"));
                Assert.That(first.DateFrom, Is.EqualTo(baseDate));
<<<<<<< HEAD:tests/Application.UnitTests/Profile/Queries/GetActivosWithPaginationQueryValidatorTest.cs
                Assert.That(first.SystemId, Is.EqualTo(1));
                Assert.That(first.Id, Is.GreaterThan(0));
=======
                Assert.That(first.PNetSystemId, Is.EqualTo(1));
>>>>>>> develop:tests/Application.FunctionalTests/Profile/Queries/GetActivosWithPaginationQueryValidatorTest.cs
                Assert.That(first.IsDeleted, Is.False);
            });

            var second = items[1];
            Assert.Multiple(() =>
            {
                Assert.That(second.Id, Is.EqualTo(2));
                Assert.That(second.Name, Is.EqualTo("MonitoreoProfile"));
                Assert.That(second.Description, Is.EqualTo("Perfil de monitoreo"));
                Assert.That(second.DateFrom, Is.EqualTo(baseDate));
<<<<<<< HEAD:tests/Application.UnitTests/Profile/Queries/GetActivosWithPaginationQueryValidatorTest.cs
                Assert.That(second.SystemId, Is.EqualTo(1));
              //  Assert.That(second.IsEnabled, Is.True);
=======
                Assert.That(second.PNetSystemId, Is.EqualTo(1));
>>>>>>> develop:tests/Application.FunctionalTests/Profile/Queries/GetActivosWithPaginationQueryValidatorTest.cs
                Assert.That(second.IsDeleted, Is.False);
            });

        }
    }
}

   
