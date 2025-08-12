using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class UpdateUserCommandUnitTest
    {

        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private UpdateUserCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new UpdateUserCommandHandler(_mockUserRepository.Object, _mockUnitOfWork.Object);
        }

        [Test]
        public async Task Handle_WithValidRequest_ShouldUpdateUserAndReturnDto()
        {
            // Arrange
            var userId = 1;
            var existingUser = new User
            {
                UserId = userId,
                Email = "old@email.com",
                Perfiles = "OldProfile",
                UserStatesId = 1,
                IsEnabled = false,
                IsDeleted = false,
                UpdatedAt = null
            };

            var command = new UpdateUserCommand
            {
                UserId = userId,
                Email = "new@email.com",
                Perfiles = "NewProfile",
                UserStatesId = 2,
                IsEnabled = true,
                IsDeleted = false
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);
            

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
           // result.IsSuccess.Should().BeTrue();
            result.Data.UserId.Should().Be(userId);

            existingUser.Email.Should().Be(command.Email);
            existingUser.Perfiles.Should().Be(command.Perfiles);
            existingUser.UserStatesId.Should().Be(command.UserStatesId);
            existingUser.IsEnabled.Should().Be(command.IsEnabled);
            existingUser.IsDeleted.Should().Be(command.IsDeleted);
            existingUser.UpdatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));

            _mockUserRepository.Verify(x => x.UpdateAsync(existingUser), Times.Once);
            _mockUnitOfWork.Verify(x => x.BeginTransactionAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public void Handle_WithNonExistingUser_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var userId = 99;
            var command = new UpdateUserCommand { UserId = userId };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage($"Usuario con ID {userId} no encontrado.");

            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
        {
            // Arrange
            var userId = 1;
            var existingUser = new User { UserId = userId };
            var command = new UpdateUserCommand { UserId = userId };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Database error");

            _mockUnitOfWork.Verify(x => x.BeginTransactionAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Never);
        }

        //[Test]
        //public async Task Handle_WithPartialUpdate_ShouldOnlyUpdateProvidedFields()
        //{
        //    // Arrange
        //    var userId = 1;
        //    var existingUser = new User
        //    {
        //        UserId = userId,
        //        Email = "original@email.com",
        //        Perfiles = "OriginalProfile",
        //        UserStatesId = 1,
        //        IsEnabled = true,
        //        IsDeleted = false,
        //        UpdatedAt = null
        //    };

        //    var command = new UpdateUserCommand
        //    {
        //        UserId = userId,
        //        Perfiles = "OriginalProfile",
        //        Email = "updated@email.com" // Solo actualizamos el email
        //        // Los demás campos quedan con sus valores por defecto
        //    };

        //    _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
        //        .ReturnsAsync(existingUser);

        //    _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
        //        .Returns(Task.CompletedTask);

        //    // Act
        //    await _handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    existingUser.Email.Should().Be("updated@email.com");
        //    existingUser.UpdatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));

        //    // Campos no actualizados (deben mantenerse igual)
        //    existingUser.Perfiles.Should().Be("OriginalProfile");
        //    existingUser.UserStatesId.Should().Be(1);
        //    existingUser.IsEnabled.Should().BeTrue();
        //    existingUser.IsDeleted.Should().BeFalse();
        //}
    }
}
