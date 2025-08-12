using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetExistingSystems;
using PNetAuthCoreService.Application.PnetSystems.Queries;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetExistingSystemUnitTest
    {
        private Mock<IPnetSystemRepository> _mockRepository;
        private GetExistingSystemQueryHandler _handler;
   

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _handler = new GetExistingSystemQueryHandler(_mockRepository.Object);
          
        }

        [Test]
        public async Task Handle_WithIsDeletedTrue_ShouldReturnDeletedSystems()
        {
            // Arrange
            var deletedSystems = new List<PnetSystem>
            {
                new PnetSystem { SystemId = 1, Name = "Deleted System", IsDeleted = true },
                new PnetSystem { SystemId = 2, Name = "Another Deleted", IsDeleted = true }
            };

            _mockRepository.Setup(x => x.GetExistingAsync(true))
                .ReturnsAsync(deletedSystems);

            var query = new GetExistingSystems { IsDeleted = true };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            _mockRepository.Verify(x => x.GetExistingAsync(true), Times.Once);
        }

        [Test]
        public async Task Handle_WithIsDeletedFalse_ShouldReturnExistingSystems()
        {
            // Arrange
            var existingSystems = new List<PnetSystem>
            {
                new PnetSystem { SystemId = 3, Name = "Active System", IsDeleted = false },
                new PnetSystem { SystemId = 4, Name = "Another Active", IsDeleted = false }
            };

            _mockRepository.Setup(x => x.GetExistingAsync(false))
                .ReturnsAsync(existingSystems);

            var query = new GetExistingSystems { IsDeleted = false };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            _mockRepository.Verify(x => x.GetExistingAsync(false), Times.Once);
        }

        
    }
}
