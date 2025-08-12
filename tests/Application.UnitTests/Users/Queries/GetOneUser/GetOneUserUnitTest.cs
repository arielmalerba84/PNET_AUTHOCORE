using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetOneUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetOneUser
{
    [TestFixture]
    public class GetOneUserUnitTest
    {
        private Mock<IUserRepository> _mockRepository;
        private GetOneUserQueryHandler _handler;
      

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _handler = new GetOneUserQueryHandler(_mockRepository.Object);
            
        }

        // Tests para el Handler
        [Test]
        public async Task Handle_WithValidUserId_ShouldReturnUser()
        {
            // Arrange
            var testUser = new User
            {
             UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = true, IsDeleted = false 
              
            };

            _mockRepository.Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(testUser);

            var query = new GetOneUserQuery { UserId = 1 };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.UserId);
            Assert.AreEqual("JSaenz", result.Data.UserName);
            _mockRepository.Verify(x => x.GetByIdAsync(1), Times.Once);
        }

        [Test]
        public async Task Handle_WithInvalidSystemId_ShouldReturnNotFound()
        {
            // Arrange
            _mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((User)null!); // Usamos el operador ! para indicar que sabemos que es null

            var query = new GetOneUserQuery { UserId = 999 };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Data.Should().BeNull();
        }

      

    }
}
