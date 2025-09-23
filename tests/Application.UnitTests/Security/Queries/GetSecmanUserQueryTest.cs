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
                    id = 1,
                    email = "user1@test.com",
                    fullname = "User One",
                    status = "Active",
                    comment = "First test user",
                    last_login = DateTime.UtcNow.AddDays(-1),
                    created = DateTime.UtcNow.AddMonths(-2),
                    updated = DateTime.UtcNow,
                    role = new List<string> { "Admin" }
                },
                new SecmanUserDto
                {
                    id = 2,
                    email = "user2@test.com",
                    fullname = "User Two",
                    status = "Inactive",
                    comment = "Second test user",
                    last_login = DateTime.UtcNow.AddDays(-5),
                    created = DateTime.UtcNow.AddMonths(-6),
                    updated = DateTime.UtcNow,
                    role = new List<string> { "User" }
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
            Assert.AreEqual("user1@test.com", result.Data[0].email);
            Assert.AreEqual("User Two", result.Data[1].fullname);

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

