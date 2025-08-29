using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Queries.Policies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Security.Queries
{
    [TestFixture]
    public class GetPoliciesQueryTest
    {
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private GetPoliciesQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _handler = new GetPoliciesQueryHandler(_secmanApiClientMock.Object);
        }

        [Test]
        public async Task Handle_Should_Return_Success_When_Api_Returns_Policies()
        {
            // Arrange
            var expectedDto = new PoliciesDto
            {
                CountSpecialCharacter = 2,
                SpecialCharacter = 1,
                MinimalLengthPassword = 8,
                CantMinimalLetter = 3,
                CantMinimalCapitalLetter = 1,
                CantMinimalNumber = 2,
                Created = DateTime.UtcNow.AddDays(-1),
                Updated = DateTime.UtcNow,
                Message = "Valid policies"
            };

            var expectedResponse = ResultResponse<PoliciesDto>.Ok(expectedDto);

            _secmanApiClientMock
                .Setup(c => c.GetPolicies())
                .ReturnsAsync(expectedResponse);

            var query = new GetPoliciesQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(expectedDto.MinimalLengthPassword, result.Data.MinimalLengthPassword);
            Assert.AreEqual(expectedDto.CantMinimalNumber, result.Data.CantMinimalNumber);
            Assert.AreEqual(expectedDto.Message, result.Data.Message);

            _secmanApiClientMock.Verify(c => c.GetPolicies(), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
        {
            // Arrange
            var expectedResponse = ResultResponse<PoliciesDto>.Failure();

            _secmanApiClientMock
                .Setup(c => c.GetPolicies())
                .ReturnsAsync(expectedResponse);

            var query = new GetPoliciesQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.Data);

            _secmanApiClientMock.Verify(c => c.GetPolicies(), Times.Once);
        }
    }
}