using Mapster;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Moq;
using PNetAuthCoreService.Infrastructure.Repositories;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class PnetSystemRepositoryUnitTest
    {

        private Mock<ApplicationDbContext> _mockContext;
        private Mock<DbSet<PnetSystem>> _mockDbSet;
        private PNetSystemRepository _repository;
        private List<PnetSystem> _testSystems;

        [SetUp]
        public void Setup()
        {
            _testSystems = new List<PnetSystem>
            {
                new PnetSystem { SystemId = 1, Name = "System A", IsEnabled = true },
                new PnetSystem { SystemId = 2, Name = "System B", IsEnabled = false },
                new PnetSystem { SystemId = 3, Name = "Another System", IsEnabled = true }
            };

            // Configurar el mock DbSet
            _mockDbSet = new Mock<DbSet<PnetSystem>>();
            _mockDbSet.As<IQueryable<PnetSystem>>().Setup(m => m.Provider).Returns(_testSystems.AsQueryable().Provider);
            _mockDbSet.As<IQueryable<PnetSystem>>().Setup(m => m.Expression).Returns(_testSystems.AsQueryable().Expression);
            _mockDbSet.As<IQueryable<PnetSystem>>().Setup(m => m.ElementType).Returns(_testSystems.AsQueryable().ElementType);
            _mockDbSet.As<IQueryable<PnetSystem>>().Setup(m => m.GetEnumerator()).Returns(_testSystems.AsQueryable().GetEnumerator());

            // Configurar el mock Context
            _mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());
            _mockContext.Setup(c => c.Set<PnetSystem>()).Returns(_mockDbSet.Object);
            _mockContext.Setup(c => c.Systems).Returns(_mockDbSet.Object);

            _repository = new PNetSystemRepository(_mockContext.Object);
        }

        [Test]
        public void GetSystemQuery_ShouldReturnQueryable()
        {
            // Act
            var result = _repository.GetSystemQuery();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeAssignableTo<IQueryable<PnetSystem>>();
            result.Count().Should().Be(3);
        }

        [Test]
        public void GetSystemQuery_WithTracking_ShouldReturnTrackedQuery()
        {
            // Act
            var result = _repository.GetSystemQuery(asTracking: true);

            // Assert
            result.Should().NotBeNull();
            // Verificar que se usa AsTracking (esto es más conceptual ya que Moq no verifica internamente)
            _mockDbSet.Verify(m => m.AsTracking(), Times.Once);
        }

        [Test]
        public async Task GetByNameAsync_ShouldReturnMatchingSystems()
        {
            // Arrange
            var searchName = "System";

            // Act
            var result = await _repository.GetByNameAsync(searchName);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().Contain(s => s.Name.Contains(searchName));
            result.Select(s => s.SystemId).Should().Contain(new[] { 1, 3 });
        }

        [Test]
        public async Task GetByNameAsync_WithNonExistingName_ShouldReturnEmpty()
        {
            // Arrange
            var searchName = "NonExisting";

            // Act
            var result = await _repository.GetByNameAsync(searchName);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Test]
        public async Task GetEnabledAsync_ShouldReturnOnlyEnabledSystems()
        {
            // Act
            var result = await _repository.GetEnabledAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.All(s => s.IsEnabled).Should().BeTrue();
            result.Select(s => s.SystemId).Should().Contain(new[] { 1, 3 });
        }

        [Test]
        public async Task AddAsync_ShouldAddSystem()
        {
            // Arrange
            var newSystem = new PnetSystem { SystemId = 4, Name = "New System" };

            // Act
            await _repository.AddAsync(newSystem);

            // Assert
            _mockDbSet.Verify(m => m.AddAsync(newSystem, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task UpdateAsync_ShouldUpdateSystem()
        {
            // Arrange
            var systemToUpdate = new PnetSystem { SystemId = 1, Name = "Updated System" };

            // Act
            await _repository.UpdateAsync(systemToUpdate);

            // Assert
            _mockDbSet.Verify(m => m.Update(systemToUpdate), Times.Once);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
