using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Queries.HealthCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Security.Queries
{
    [TestFixture]
    public class GetHealthCheckQueryTests
    {
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private GetHealthCheckQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _handler = new GetHealthCheckQueryHandler(_secmanApiClientMock.Object);
        }

        [Test]
        public async Task Handle_Should_Return_Success_When_Api_Returns_HealthCheck()
        {
            // Arrange
            var expectedDto = new HealthCheckDto
            {
                service_name = "AuthService",
                status = true,
                date = DateTime.UtcNow.ToArgentinaTime(),
            };

            var expectedResponse = ResultResponse<HealthCheckDto>.Ok(expectedDto);

            _secmanApiClientMock
                .Setup(c => c.GetHealthCheck())
                .ReturnsAsync(expectedResponse);

            var query = new GetHealthCheckQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(expectedDto.service_name, result.Data.service_name);
            Assert.AreEqual(expectedDto.status, result.Data.status);

            _secmanApiClientMock.Verify(c => c.GetHealthCheck(), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
        {
            // Arrange
            var expectedResponse = ResultResponse<HealthCheckDto>.Failure();

            _secmanApiClientMock
                .Setup(c => c.GetHealthCheck())
                .ReturnsAsync(expectedResponse);

            var query = new GetHealthCheckQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.Data);

            _secmanApiClientMock.Verify(c => c.GetHealthCheck(), Times.Once);
        }
    }
}
