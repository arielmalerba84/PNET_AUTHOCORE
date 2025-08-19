using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Security.Queries.SecmanUsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Security.Queries
{
    [TestFixture]
    public class GetSecmanUserQueryTest
    {
   
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private GetSecmanUsersQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _handler = new GetSecmanUsersQueryHandler(_secmanApiClientMock.Object);
        }

        [Test]
        public async Task Handle_Should_Return_Success_When_Api_Returns_Users()
        {
            // Arrange
            var expectedUsers = new List<SecmanUserDto>
            {
                new SecmanUserDto
                {
                    Id = 1,
                    Email = "user1@test.com",
                    FullName = "User One",
                    Status = "Active",
                    Comment = "First test user",
                    LastLogin = DateTime.UtcNow.AddDays(-1),
                    Created = DateTime.UtcNow.AddMonths(-2),
                    Updated = DateTime.UtcNow,
                    Role = new List<string> { "Admin" }
                },
                new SecmanUserDto
                {
                    Id = 2,
                    Email = "user2@test.com",
                    FullName = "User Two",
                    Status = "Inactive",
                    Comment = "Second test user",
                    LastLogin = DateTime.UtcNow.AddDays(-5),
                    Created = DateTime.UtcNow.AddMonths(-6),
                    Updated = DateTime.UtcNow,
                    Role = new List<string> { "User" }
                }
            };

            var expectedResponse = ResultResponse<List<SecmanUserDto>>.Ok(expectedUsers);

            _secmanApiClientMock
                .Setup(c => c.GetSecmanUsers())
                .ReturnsAsync(expectedResponse);

            var query = new GetSecmanUsersQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(2, result.Data.Count);
            Assert.AreEqual("user1@test.com", result.Data[0].Email);
            Assert.AreEqual("User Two", result.Data[1].FullName);

            _secmanApiClientMock.Verify(c => c.GetSecmanUsers(), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
        {
            // Arrange
            var expectedResponse = ResultResponse<List<SecmanUserDto>>.Failure();

            _secmanApiClientMock
                .Setup(c => c.GetSecmanUsers())
                .ReturnsAsync(expectedResponse);

            var query = new GetSecmanUsersQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.Data);

            _secmanApiClientMock.Verify(c => c.GetSecmanUsers(), Times.Once);
        }
    }
}

