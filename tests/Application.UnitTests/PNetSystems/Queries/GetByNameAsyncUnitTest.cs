using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetByNameAsync;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetEnabledSystems;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetByNameAsyncUnitTest
    {
        private Mock<IPnetSystemRepository> _mockRepository;
        private GetByNameAsynQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _handler = new GetByNameAsynQueryHandler(_mockRepository.Object);
        }


     
        [Test]
        public async Task Handle_WithExistingName_ShouldReturnSystem()
        {
            // Arrange
            // Arrange
            var systems = new List<PnetSystem>
        {
            new PnetSystem
            {
                SystemId = 1,
                Name = "Existing System",
                IsEnabled = true
            }
        };

            _mockRepository.Setup(x => x.GetByNameAsync("Existing System"))
                          .ReturnsAsync(systems);

            var query = new GetByNameAsync { Name = "Existing System" };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.Count); // Accedemos a Data primero
            Assert.AreEqual("Existing System", result.Data[0].Name);
            _mockRepository.Verify(x => x.GetByNameAsync("Existing System"), Times.Once);
        }

        [Test]
        public async Task Handle_WithNonExistingName_ShouldReturnNull()
        {
            // Arrange
            var nonExistingName = "NombreQueNoExiste123";
            var query = new GetByNameAsync { Name = nonExistingName };

            // Mock del repositorio: Simula que no encontró resultados
            _mockRepository
                .Setup(x => x.GetByNameAsync(nonExistingName))
                .ReturnsAsync(new List<PnetSystem>()); // Lista vacía

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success); // Debe ser exitoso (aunque no haya datos)
            Assert.IsNotNull(result.Data); // La lista existe...
            Assert.IsEmpty(result.Data);   // ...pero está vacía

            // Verifica que se llamó al repositorio con el nombre correcto
            _mockRepository.Verify(
                x => x.GetByNameAsync(nonExistingName),
                Times.Once
            );
        }

    }
}
