using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.PNetSystems.Commands.CreateSystem;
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
      
   
            private Mock<IPNetSystemRepository> _mockRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private  Mock<IApiKeyService> _mockApiKey;
        private CreateSystemCommandHandler _handler;

            [SetUp]
            public void Setup()
            {
                _mockRepository = new Mock<IPNetSystemRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockApiKey = new Mock<IApiKeyService>();
            /// _handler = new CreateSystemCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object,_mockApiKey.Object);
            _handler = new CreateSystemCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }

            
       
     
        [Test]
            public async Task Handle_WithDefaultValues_ShouldCreateSystemWithDefaults()
            {
                // Arrange
                var command = new CreateSystemCommand
                {
                    Name = "Test System",
                   // SystemXApiKey = "test-api-key",
                    SystemCode = "Code1"
                };

                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PNetSystem>()))
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .Returns(Task.CompletedTask);

                // Act
                var result = await _handler.Handle(command, CancellationToken.None);

                // Assert
                _mockRepository.Verify(x => x.AddAsync(It.Is<PNetSystem>(s =>
                    s.IsEnabled && !s.IsDeleted && s.Description == null 
                )), Times.Once);
            }

            [Test]
            public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
            {
                // Arrange
                var command = new CreateSystemCommand
                {
                    Name = "Test System"
                   // SystemXApiKey = "test-api-key"
                };

                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PNetSystem>()))
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .ThrowsAsync(new Exception("Error al Guardar los datos"));

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

                await act.Should().ThrowAsync<Exception>()
                    .WithMessage("Error al Guardar los datos");

            }

            [Test]
            public async Task Handle_WithCustomCreatedAt_ShouldUseProvidedValue()
            {
                // Arrange
                var customDate = DateTime.Now;
                var command = new CreateSystemCommand
                {
                    Name = "Test System",
                  //  SystemXApiKey = "test-api-key",
                    CreatedAt = customDate
                };

                PNetSystem? createdSystem = null;
                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PNetSystem>()))
                    .Callback<PNetSystem>(system => createdSystem = system)
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .Returns(Task.CompletedTask);

                // Act
                await _handler.Handle(command, CancellationToken.None);

                // Assert
                createdSystem?.CreatedAt.Should().BeCloseTo(customDate, precision: TimeSpan.FromSeconds(1));
        }

            [Test]
            public async Task Handle_WithUpdateAtProvided_ShouldUseProvidedValue()
            {
                // Arrange
              
                var command = new CreateSystemCommand
                {
                    Name = "Test System"
                  //  SystemXApiKey = "test-api-key"
                  //  UpdateAt = null
                };

                PNetSystem? createdSystem = null;
                _mockRepository.Setup(x => x.AddAsync(It.IsAny<PNetSystem>()))
                    .Callback<PNetSystem>(system => createdSystem = system)
                    .Returns(Task.CompletedTask);

                _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                    .Returns(Task.CompletedTask);

                // Act
                await _handler.Handle(command, CancellationToken.None);

                // Assert
                createdSystem?.UpdateAt.Should().Be(null);
            }
        }
}
