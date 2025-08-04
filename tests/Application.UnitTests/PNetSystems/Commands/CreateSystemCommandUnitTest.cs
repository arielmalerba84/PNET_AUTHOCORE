using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.CreateSystem;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Events;
using System;
using System.Threading;
using System.Threading.Tasks;
namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Commands
{
    [TestFixture]
    public class CreateSystemCommandUnitTest
    {
      
   
            private Mock<IPnetSystemRepository> _mockRepository;
            private Mock<IUnitOfWork> _mockUnitOfWork;
            private CreateSystemCommandHandler _handler;

            [SetUp]
            public void Setup()
            {
                _mockRepository = new Mock<IPnetSystemRepository>();
                _mockUnitOfWork = new Mock<IUnitOfWork>();
                _handler = new CreateSystemCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
            }

            
       
     
        [Test]
            public async Task Handle_WithDefaultValues_ShouldCreateSystemWithDefaults()
            {
                // Arrange
                var command = new CreateSystemCommand
                {
                    Name = "Test System",
                    SystemXApiKey = "test-api-key"
                };

                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PnetSystem>()))
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .Returns(Task.CompletedTask);

                // Act
                var result = await _handler.Handle(command, CancellationToken.None);

                // Assert
                _mockRepository.Verify(x => x.AddAsync(It.Is<PnetSystem>(s =>
                    s.IsEnabled && !s.IsDeleted && s.Description == null && s.SystemCode == null
                )), Times.Once);
            }

            [Test]
            public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
            {
                // Arrange
                var command = new CreateSystemCommand
                {
                    Name = "Test System",
                    SystemXApiKey = "test-api-key"
                };

                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PnetSystem>()))
                    .Returns(Task.CompletedTask);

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
            public async Task Handle_WithCustomCreatedAt_ShouldUseProvidedValue()
            {
                // Arrange
                var customDate = new DateTime(2023, 1, 1);
                var command = new CreateSystemCommand
                {
                    Name = "Test System",
                    SystemXApiKey = "test-api-key",
                    CreatedAt = customDate
                };

                PnetSystem? createdSystem = null;
                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PnetSystem>()))
                    .Callback<PnetSystem>(system => createdSystem = system)
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .Returns(Task.CompletedTask);

                // Act
                await _handler.Handle(command, CancellationToken.None);

                // Assert
                createdSystem?.CreatedAt.Should().Be(customDate);
            }

            [Test]
            public async Task Handle_WithUpdateAtProvided_ShouldUseProvidedValue()
            {
                // Arrange
                var customDate = new DateTime(2023, 1, 1);
                var command = new CreateSystemCommand
                {
                    Name = "Test System",
                    SystemXApiKey = "test-api-key",
                    UpdateAt = customDate
                };

                PnetSystem? createdSystem = null;
                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PnetSystem>()))
                    .Callback<PnetSystem>(system => createdSystem = system)
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .Returns(Task.CompletedTask);

                // Act
                await _handler.Handle(command, CancellationToken.None);

                // Assert
                createdSystem?.UpdateAt.Should().Be(customDate);
            }
        }
}
