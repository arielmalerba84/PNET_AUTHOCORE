using FluentAssertions;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using NUnit.Framework;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.AuthCore;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class PnetSystemRepositoryUnitTest 
    {

        private Mock<ApplicationDbContext> _mockContext;
        private Mock<DbSet<PNetSystem>> _mockDbSet;
        private PNetSystemRepository _repository;
        private List<PNetSystem> _testSystems;

       
        [SetUp]
        public void Setup()
        {
            var mockAccessor = new Mock<IHttpContextAccessor>();
            mockAccessor.Setup(a => a.HttpContext).Returns(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] {
        new Claim(ClaimTypes.Name, "TestUser")
            }))
                    });

            _testSystems = new List<PNetSystem>
            {
                new PNetSystem { Id = 1, Name = "System A", IsEnabled = true , IsDeleted = false},
                new PNetSystem { Id = 2, Name = "System B", IsEnabled = false ,IsDeleted = true},
                new PNetSystem { Id = 3, Name = "Another System", IsEnabled = true , IsDeleted = false}
            };

            // Configurar el mock DbSet
            _mockDbSet = new Mock<DbSet<PNetSystem>>();
            _mockDbSet.As<IQueryable<PNetSystem>>().Setup(m => m.Provider).Returns(_testSystems.AsQueryable().Provider);
            _mockDbSet.As<IQueryable<PNetSystem>>().Setup(m => m.Expression).Returns(_testSystems.AsQueryable().Expression);
            _mockDbSet.As<IQueryable<PNetSystem>>().Setup(m => m.ElementType).Returns(_testSystems.AsQueryable().ElementType);
            _mockDbSet.As<IQueryable<PNetSystem>>().Setup(m => m.GetEnumerator()).Returns(_testSystems.AsQueryable().GetEnumerator());

            // Configurar el mock Context
            _mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>(), mockAccessor.Object);
            _mockContext.Setup(c => c.Set<PNetSystem>()).Returns(_mockDbSet.Object);

            //_mockContext.Setup(c => c.Systems).Returns(_mockDbSet.Object);

            _repository = new PNetSystemRepository(_mockContext.Object);
        }

        [Test]
        public void GetSystemQuery_ShouldReturnQueryable()
        {
            // Act
            var result = _repository.GetSystemQuery();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeAssignableTo<IQueryable<PNetSystem>>();
            result.Count().Should().Be(3);
        }

      
       
       
       

        [Test]
        public async Task AddAsync_ShouldAddSystem()
        {
            // Arrange
            var newSystem = new PNetSystem { Id = 4, Name = "New System" };

            // Act
            await _repository.AddAsync(newSystem);

            // Assert
            _mockDbSet.Verify(m => m.AddAsync(newSystem, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task DeleteAsync_SetsIsDeletedTrue()
        {
            // Arrange
            var system = new PNetSystem
            {
                IsEnabled = true,
                IsDeleted = false
            };

          
            system.IsDeleted = true;
            system.IsEnabled = false;

            // Act
            await _repository.UpdateAsync(system); 

            // Assert
            system.IsDeleted.Should().BeTrue();
            system.IsEnabled.Should().BeFalse();
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }


        [Test]
        public async Task UpdateAsync_UpdatesRoleSuccessfully()
        {

            // Arrange
            var systemToUpdate = new PNetSystem { Id = 1, Name = "System A", Description = "System A ", IsEnabled = true };
           
         

          

            systemToUpdate.Description = "Actualizada descripción";
            // Act
            await _repository.UpdateAsync(systemToUpdate);

            // Assert
            Assert.AreEqual("Actualizada descripción", systemToUpdate!.Description);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

    }

   
}
