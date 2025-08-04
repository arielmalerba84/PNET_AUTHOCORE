using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Commands
{
    [TestFixture]
    public class UpdateSystemCommandUnitTest
    {


        
        private Mock<IPnetSystemRepository> _mockRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private UpdateSystemCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new UpdateSystemCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }

        [Test]
        public async Task Handle_WithValidRequest_ShouldUpdateSystemAndReturnId()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem
            {
                SystemId = systemId,
                Name = "Old Name",
                Description = "Old Description",
                IsEnabled = false
            };

            var command = new UpdateSystemCommand
            {
                SystemId = systemId,
                Name = "New Name",
                Description = "New Description",
                SystemXApiKey = "new-api-key",
                SystemCode = "NEW-CODE",
                IsEnabled = true,
                IsDeleted = false
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Data.Should().Be(systemId);
            existingSystem.Name.Should().Be(command.Name);
            existingSystem.Description.Should().Be(command.Description);
            existingSystem.SystemXApiKey.Should().Be(command.SystemXApiKey);
            existingSystem.SystemCode.Should().Be(command.SystemCode);
            existingSystem.IsEnabled.Should().Be(command.IsEnabled);
            existingSystem.IsDeleted.Should().Be(command.IsDeleted);
            existingSystem.UpdateAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

            _mockRepository.Verify(x => x.UpdateAsync(existingSystem), Times.Once);
            _mockUnitOfWork.Verify(x => x.BeginTransactionAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public void Handle_WithNonExistingSystem_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var systemId = 99;
            var command = new UpdateSystemCommand { SystemId = systemId };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync((PnetSystem?)null);

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage($"Sistema con ID {systemId} no encontrado.");

            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenUpdateAtNotProvided_ShouldSetCurrentDateTime()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem { SystemId = systemId };
            var command = new UpdateSystemCommand { SystemId = systemId };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSystem.UpdateAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Test]
        public async Task Handle_WhenUpdateAtProvided_ShouldUseProvidedDateTime()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem { SystemId = systemId };
            var customDate = new DateTime(2023, 1, 1);
            var command = new UpdateSystemCommand
            {
                SystemId = systemId,
                UpdateAt = customDate
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSystem.UpdateAt.Should().Be(customDate);
        }

        [Test]
        public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem { SystemId = systemId };
            var command = new UpdateSystemCommand { SystemId = systemId };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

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

        [Test]
        public async Task Handle_WithPartialUpdate_ShouldOnlyUpdateProvidedFields()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem
            {
                SystemId = systemId,
                Name = "Original Name",
                Description = "Original Description",
                IsEnabled = true,
                IsDeleted = false
            };

            var command = new UpdateSystemCommand
            {
                SystemId = systemId,
                Name = "Updated Name" 
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSystem.Name.Should().Be("Updated Name");
            existingSystem.Description.Should().Be("Original Description");
            existingSystem.IsEnabled.Should().BeTrue();
            existingSystem.IsDeleted.Should().BeFalse();
        }
    }
}

