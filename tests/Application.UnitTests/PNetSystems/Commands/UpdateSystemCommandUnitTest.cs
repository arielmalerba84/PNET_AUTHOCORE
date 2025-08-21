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
                Id = systemId,
                Name = "Old Name",
                Description = "Old Description",
                IsEnabled = false
            };

            var command = new UpdateSystemCommand
            {
                Id = systemId,
              //  Name = "New Name",
               Description = "New Description",
             
                IsEnabled = true,
               
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Data.Id.Should().Be(systemId);
            //existingSystem.Name.Should().Be(command.Name);
            existingSystem.Description.Should().Be(command.Description);
           
            existingSystem.IsEnabled.Should().Be(command.IsEnabled);
      
            existingSystem.UpdateAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));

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
            var command = new UpdateSystemCommand { Id = systemId };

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
            var existingSystem = new PnetSystem { Id = systemId , Description = "old description", CreatedAt = DateTime.Now,UpdateAt = null};
<<<<<<< HEAD
            var command = new UpdateSystemCommand { Id = systemId, Description = "new description" };
=======
            var command = new UpdateSystemCommand { SystemId = systemId, Description = "new description" };
>>>>>>> develop

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSystem.UpdateAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
        }

        [Test]
        public async Task Handle_WhenUpdateAtProvided_ShouldUseProvidedDateTime()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem { Id = systemId };
            var customDate = DateTime.Now;
            var command = new UpdateSystemCommand
            {
                Id = systemId,
                UpdateAt = customDate
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSystem.UpdateAt.Should().BeCloseTo(customDate, precision: TimeSpan.FromSeconds(1));
        }

        [Test]
        public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem { Id = systemId };
<<<<<<< HEAD
            var command = new UpdateSystemCommand { Id = systemId };
=======
            var command = new UpdateSystemCommand { SystemId = systemId };
>>>>>>> develop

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
                Id = systemId,
                Name = "Original Name",
                Description = "Original Description",
                SystemXApiKey = "OriginalKey",
                SystemCode = "OriginalCode",
                IsEnabled = true,
                IsDeleted = false,
                UpdateAt = DateTime.Now.AddDays(-1)
            };

            var command = new UpdateSystemCommand
            {
                Id = systemId,
                Description = "Updated Description", // Solo actualizamos descripción
                IsEnabled = false // Y el estado
                                  // Name, SystemXApiKey y SystemCode quedan como null/no proporcionados
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSystem.Description.Should().Be("Updated Description");
            existingSystem.IsEnabled.Should().BeFalse();
            existingSystem.UpdateAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));

            // Campos no actualizados (deben mantenerse igual)
            existingSystem.Name.Should().Be("Original Name");
            existingSystem.SystemXApiKey.Should().Be("OriginalKey");
            existingSystem.SystemCode.Should().Be("OriginalCode");
            existingSystem.IsDeleted.Should().BeFalse();
        }
    }
}

