using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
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
    public class GetEnabledSystemsUnitTest
    {

        private Mock<IPnetSystemRepository> _mockRepository;
        private GetEnabledSystemsQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _handler = new GetEnabledSystemsQueryHandler(_mockRepository.Object);
        }

        [Test]
        public async Task Handle_WithEnabledTrue_ShouldReturnEnabledSystems()
        {
            // Arrange
            var enabledSystems = new List<PnetSystem>
            {
                new PnetSystem { SystemId = 1, Name = "System A", IsEnabled = true },
                new PnetSystem { SystemId = 2, Name = "System B", IsEnabled = true }
            };

            _mockRepository.Setup(x => x.GetEnabledAsync(true))
                .ReturnsAsync(enabledSystems);

            var query = new GetEnabledSystems { IsEnabled = true };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            _mockRepository.Verify(x => x.GetEnabledAsync(true), Times.Once);
        }

        [Test]
        public async Task Handle_WithEnabledFalse_ShouldReturnDisabledSystems()
        {
            // Arrange
            var disabledSystems = new List<PnetSystem>
            {
                new PnetSystem { SystemId = 3, Name = "System C", IsEnabled = false }
            };

            _mockRepository.Setup(x => x.GetEnabledAsync(false))
                .ReturnsAsync(disabledSystems);

            var query = new GetEnabledSystems { IsEnabled = false };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.Count);
            _mockRepository.Verify(x => x.GetEnabledAsync(false), Times.Once);
        }
    }
}
