using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Commands.DeleteUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class DeleteUserCommandUnitTest
    {
        private Mock<IUserRepository> _mockRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private DeleteUserCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new DeleteUserCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }

        [Test]
        public void Handle_WithNonExistingUserId_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var userId = 99;

            _mockRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            var command = new DeleteUserCommand { UserId = userId };

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage($"Usuario con ID {userId} no encontrado.");

            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenUserAlreadyDeleted_ShouldStillProcess()
        {
            // Arrange
            var userId = 1;
            var existingUser = new User
            {
                UserId = userId,
                IsDeleted = true, // Ya estaba borrado
                IsEnabled = false
            };

            _mockRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);

            var command = new DeleteUserCommand { UserId = userId };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            existingUser.IsDeleted.Should().BeTrue(); // Sigue estando borrado
            existingUser.IsEnabled.Should().BeFalse(); // Sigue deshabilitado

            _mockRepository.Verify(x => x.UpdateAsync(existingUser), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
        }


    }
}
