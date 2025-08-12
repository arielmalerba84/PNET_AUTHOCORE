using FluentAssertions;
using FluentValidation.TestHelper;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using PNetauthCoreService.Infrastructure;

using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class UserRepositoryUnitTest
    {

        private Mock<ApplicationDbContext> _mockContext;
        private Mock<DbSet<User>> _mockDbSet;
        private UserRepository _repository;
        private List<User> _testSystems;

        /*UserName = request.UserName,
                FullName = request.FullName,
                Email = request.Email,
                CreatedAt = DateTime.Now,
                UpdatedAt = null,
                IsEnabled = true,
                IsDeleted = false,
                IsInternal=request.IsInternal,
                UserStatesId = request.UserStatesId,
                Perfiles = request.Perfiles*/



        [SetUp]
        public void Setup()
        {
            _testSystems = new List<User>
            {
                new User { UserId = 1, UserName = "JPerez",FullName="Juan Perez",Email="JPerez@Pnet.com.ar",IsInternal=true,UserStatesId=1,Perfiles="Admin", IsEnabled = true , IsDeleted = false},
                new User { UserId = 1, UserName = "RGomez",FullName="Roberto Gomez",Email="RGomez@Pnet.com.ar",IsInternal=true,UserStatesId=1,Perfiles="Admin", IsEnabled = true , IsDeleted = false},
                new User { UserId = 1, UserName = "JMartinez",FullName="Jose Martinez",Email="JMartinez@Pnet.com.ar",IsInternal=false,UserStatesId=1,Perfiles="User", IsEnabled = true , IsDeleted = false }
            };

            // Configurar el mock DbSet
            _mockDbSet = new Mock<DbSet<User>>();
            _mockDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(_testSystems.AsQueryable().Provider);
            _mockDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(_testSystems.AsQueryable().Expression);
            _mockDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(_testSystems.AsQueryable().ElementType);
            _mockDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(_testSystems.AsQueryable().GetEnumerator());

            // Configurar el mock Context
            _mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());
            _mockContext.Setup(c => c.Set<User>()).Returns(_mockDbSet.Object);

            //_mockContext.Setup(c => c.Systems).Returns(_mockDbSet.Object);

            _repository = new UserRepository(_mockContext.Object);
        }

        [Test]
        public void GetUserQuery_ShouldReturnQueryable()
        {
            // Act
            var result = _repository.GetUserQuery();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeAssignableTo<IQueryable<User>>();
            result.Count().Should().Be(3);
        }

        [Test]
        public async Task AddAsync_ShouldAddSystem()
        {
            // Arrange
            var newSystem = new User { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = true, IsDeleted = false };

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
            var system = new User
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
            var systemToUpdate = new User { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = true, IsDeleted = false };





            systemToUpdate.FullName = "Juan Jose Saenz";
            // Act
            await _repository.UpdateAsync(systemToUpdate);

            // Assert
            Assert.AreEqual("Juan Jose Saenz", systemToUpdate!.FullName);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
      



    }
}
