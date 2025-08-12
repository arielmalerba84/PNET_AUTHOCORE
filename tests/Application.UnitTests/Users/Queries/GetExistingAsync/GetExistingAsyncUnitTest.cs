using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetExistingAsync;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetExistingAsync
{
    public class GetExistingAsyncUnitTest
    {

        private Mock<IUserRepository> _mockRepository;
        private GetExistingAsyncQueryHandler _handler;


        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _handler = new GetExistingAsyncQueryHandler(_mockRepository.Object);

        }

        [Test]
        public async Task Handle_WithIsDeletedTrue_ShouldReturnDeletedUsers()
        {
            // Arrange
            var deletedUsers = new List<User>
            {
                //new User { SystemId = 1, Name = "Deleted System", IsDeleted = true },
                //new User { SystemId = 2, Name = "Another Deleted", IsDeleted = true }
                 new User { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = false, IsDeleted = true },
                  new User { UserId = 1, UserName = "JGomez", FullName = "Jose Gomez", Email = "JGomez@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = false, IsDeleted = true }
            };

            _mockRepository.Setup(x => x.GetExistingAsync(true))
                .ReturnsAsync(deletedUsers);

            var query = new GetExistingUser { IsDeleted = true };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            _mockRepository.Verify(x => x.GetExistingAsync(true), Times.Once);
        }

        [Test]
        public async Task Handle_WithIsDeletedFalse_ShouldReturnExistingUsers()
        {
            // Arrange
            var existingUsers = new List<User>
            {
                 new User { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = false, IsDeleted = false },
                  new User { UserId = 1, UserName = "JGomez", FullName = "Jose Gomez", Email = "JGomez@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = false, IsDeleted = false }

            };

            _mockRepository.Setup(x => x.GetExistingAsync(false))
                .ReturnsAsync(existingUsers);

            var query = new GetExistingUser { IsDeleted = false };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            _mockRepository.Verify(x => x.GetExistingAsync(false), Times.Once);
        }

    }
}
