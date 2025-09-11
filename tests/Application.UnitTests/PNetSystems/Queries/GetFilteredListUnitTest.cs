using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetFilteredList;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    internal class GetFilteredListUnitTest
    {
        private Mock<IPNetSystemRepository> _mockRepository;
        private GetFilteredListQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPNetSystemRepository>();
            _handler = new GetFilteredListQueryHandler(_mockRepository.Object);
        }

        [Test]
        public async Task Handle_WithExistingName_ShouldReturnPaginatedSystems()
        {
            // Arrange
            var systems = new List<PNetSystem>
            {
                new PNetSystem
                {
                    Id = 1,
                    Name = "TestSystem",
                    // Añade aquí otras propiedades necesarias de PnetSystem
                }
            };

            var paginatedSystems = new PaginatedList<PNetSystem>(systems, 1, 1, 1);

            _mockRepository.Setup(x => x.GetByNameAsync("TestSystem"))
                          .ReturnsAsync(systems);

            _mockRepository.Setup(x => x.GetFilteredList("TestSystem", 1, 10,false))
                          .ReturnsAsync(paginatedSystems);

            var query = new GetFilteredList
            {
                Name = "TestSystem",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count);
            var firstSystem = result.Items.First();
            Assert.AreEqual("TestSystem", firstSystem.Name);
            Assert.AreEqual(1, result.TotalCount);
            Assert.AreEqual(1, result.PageNumber);

            _mockRepository.Verify(x => x.GetFilteredList("TestSystem", 1, 10, false), Times.Once);
        }

        [Test]
        public async Task Handle_WithNonExistingName_ShouldReturnEmptyPaginatedResult()
        {
            // Arrange
            var nonExistingName = "NonExistingSystem";
            var emptySystems = new List<PNetSystem>();
            var emptyPaginatedSystems = new PaginatedList<PNetSystem>(emptySystems, 0, 1, 0);

            _mockRepository.Setup(x => x.GetByNameAsync(nonExistingName))
                          .ReturnsAsync(emptySystems);

            _mockRepository.Setup(x => x.GetFilteredList(nonExistingName, 1, 10, false))
                          .ReturnsAsync(emptyPaginatedSystems);

            var query = new GetFilteredList
            {
                Name = nonExistingName,
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsEmpty(result.Items);
            Assert.AreEqual(0, result.TotalCount);
            Assert.AreEqual(1, result.PageNumber);
            Assert.AreEqual(0, result.TotalPages);

            _mockRepository.Verify(x => x.GetFilteredList(nonExistingName, 1, 10, false), Times.Once);
        }
    }
}
