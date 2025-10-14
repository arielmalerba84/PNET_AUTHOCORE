using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserStates.Queries.GetUserStates;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.UserStates.Queries.GetUserStates
{
    [TestFixture]
    public class GetUserStatesUnitTest
    {
        private Mock<IUserStatesRepository> _mockRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private GetUserStatesQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserStatesRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new GetUserStatesQueryHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }

        [Test]
        public async Task Handle_WithExistingSearch_ShouldReturnPaginatedUserStates()
        {
            // Arrange
            var userStates = new List<UserState>
            {
                new UserState {
                    Id = 1,
                    Name = "Active",
                    Description = "Active user state",
                    SecmanStatesId = 1,
                    IsEnabled = true,
                    IsDeleted = false
                },
                new UserState {
                    Id = 2,
                    Name = "Inactive",
                    Description = "Inactive user state",
                    SecmanStatesId = 2,
                    IsEnabled = false,
                    IsDeleted = false
                }
            };

            _mockRepository.Setup(x => x.GetUserStates("Active"))
                          .Returns(userStates.AsQueryable());

            var query = new GetUserStatesQuery
            {
                Search = "Active",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Items.Count);
            Assert.AreEqual(2, result.TotalCount);
            Assert.AreEqual(1, result.PageNumber);

            var firstState = result.Items.First();
            Assert.AreEqual("Active", firstState.Name);
            Assert.AreEqual("Active user state", firstState.Description);

            _mockRepository.Verify(x => x.GetUserStates("Active"), Times.Once);
        }

        [Test]
        public async Task Handle_WithNonExistingSearch_ShouldReturnEmptyPaginatedResult()
        {
            // Arrange
            var emptyUserStates = new List<UserState>();

            _mockRepository.Setup(x => x.GetUserStates("NonExisting"))
                          .Returns(emptyUserStates.AsQueryable());

            var query = new GetUserStatesQuery
            {
                Search = "NonExisting",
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

            _mockRepository.Verify(x => x.GetUserStates("NonExisting"), Times.Once);
        }

        [Test]
        public async Task Handle_WithPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            var userStates = new List<UserState>();

            // Create 15 user states for testing pagination
            for (int i = 1; i <= 15; i++)
            {
                userStates.Add(new UserState
                {
                    Id = i,
                    Name = $"State {i}",
                    Description = $"Description {i}",
                    IsEnabled = true,
                    IsDeleted = false
                });
            }

            _mockRepository.Setup(x => x.GetUserStates(""))
                          .Returns(userStates.AsQueryable());

            var query = new GetUserStatesQuery
            {
                Search = "",
                PageNumber = 2, // Second page
                PageSize = 5    // 5 items per page
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(5, result.Items.Count); // Should have 5 items on page 2
            Assert.AreEqual(15, result.TotalCount); // Total should be 15
            Assert.AreEqual(2, result.PageNumber);  // Current page should be 2
            Assert.AreEqual(3, result.TotalPages);  // Total pages should be 3 (15/5=3)

            // Verify that the items are correctly ordered and paginated
            var firstItem = result.Items.First();
            Assert.AreEqual("State 14", firstItem.Name); // Page 2 should start with item 6

            _mockRepository.Verify(x => x.GetUserStates(""), Times.Once);
        }
    }
}
