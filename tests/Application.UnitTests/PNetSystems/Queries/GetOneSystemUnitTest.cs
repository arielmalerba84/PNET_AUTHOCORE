using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetOneSystem;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetOneSystemUnitTest
    {

        private Mock<IPnetSystemRepository> _mockRepository;
        private GetOneSystemQueryHandler _handler;
        private GetOneSystemQueryValidator _validator;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _handler = new GetOneSystemQueryHandler(_mockRepository.Object);
            _validator = new GetOneSystemQueryValidator(_mockRepository.Object);
        }

        // Tests para el Handler
        [Test]
        public async Task Handle_WithValidSystemId_ShouldReturnSystem()
        {
            // Arrange
            var testSystem = new PnetSystem
            {
                SystemId = 1,
                Name = "Test System",
                IsEnabled = true
            };

            _mockRepository.Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(testSystem);

            var query = new GetOneSystem { SystemId = 1 };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.SystemId);
            Assert.AreEqual("Test System", result.Data.Name);
            _mockRepository.Verify(x => x.GetByIdAsync(1), Times.Once);
        }

        [Test]
        public async Task Handle_WithInvalidSystemId_ShouldReturnNotFound()
        {
            // Arrange
            _mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((PnetSystem)null!); // Usamos el operador ! para indicar que sabemos que es null

            var query = new GetOneSystem { SystemId = 999 };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Data.Should().BeNull(); 
        }

        // Tests para el Validator
        
    }
}
