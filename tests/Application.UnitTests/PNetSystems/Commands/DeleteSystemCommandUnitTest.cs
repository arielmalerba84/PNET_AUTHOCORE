using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.DeleteSystem;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Commands
{
    [TestFixture]
    public class DeleteSystemCommandUnitTest
    {
        private Mock<IPnetSystemRepository> _mockRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private DeleteSystemCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new DeleteSystemCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }

        [Test]
        public async Task Handle_WithValidSystemId_ShouldSetIsDeletedToTrue()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem
            {
                SystemId = systemId,
                IsDeleted = false,
                Name = "Test System"
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var command = new DeleteSystemCommand
            {
                SystemId = systemId,
                IsDeleted = true
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            // result.Should().Be(systemId);
            result.Should().NotBeNull();
            result.Data.Should().Be(systemId);
            existingSystem.IsDeleted.Should().BeTrue();
            existingSystem.UpdateAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

            _mockRepository.Verify(x => x.UpdateAsync(existingSystem), Times.Once);
            _mockUnitOfWork.Verify(x => x.BeginTransactionAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public void Handle_WithNonExistingSystemId_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var systemId = 99;

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync((PnetSystem?)null);

            var command = new DeleteSystemCommand { SystemId = systemId };

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage($"Sistema con ID {systemId} no encontrado.");

            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem { SystemId = systemId };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .ThrowsAsync(new Exception("Database error"));

            var command = new DeleteSystemCommand { SystemId = systemId };

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<Exception>().WithMessage("Database error");

            _mockUnitOfWork.Verify(x => x.BeginTransactionAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_WhenSystemAlreadyDeleted_ShouldStillProcess()
        {
            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem
            {
                SystemId = systemId,
                IsDeleted = true // Ya estaba borrado
            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            var command = new DeleteSystemCommand
            {
                SystemId = systemId,
                IsDeleted = true
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().Be(systemId);

            // Verificar que se actualizó con el valor correcto
            _mockRepository.Verify(x => x.UpdateAsync(existingSystem), Times.Once);
        }

        //[Test]
        //public async Task Handle_WhenRepositoryFails_ShouldReturnFailedResult()
        //{
        //    // Arrange
        //    var expectedError = ErrorCodeResponse.FieldDataInvalid;

        //    _mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
        //        .ThrowsAsync(new Exception("Database error"));

         
        //    // Act
        //    var result = await _handler.Handle(new DeleteSystemCommand(), CancellationToken.None);

        //    // Assert
        //    result.Success.Should().BeFalse();
        //    result.Errors.Should().NotBeEmpty();
        //    result.Errors.Should().Be(expectedError);
        //    _mockRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        //}

    }
}
