using MediatR;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.UserPNetSystems.Dto;
using PNetAuthCoreService.Application.UserPNetSystems.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.FunctionalTests.Controllers
{
    [TestFixture]
    public class UserPNetSystemControllerTest
    {
        private Mock<ISender> _senderMock;
        private UserPNetSystemController _controller;

        [SetUp]
        public void SetUp()
        {
            _senderMock = new Mock<ISender>();
            _controller = new UserPNetSystemController();
        }

        [Test]
        public async Task GetActiveSystemsByUserId_ReturnsExpectedResult()
        {
            //Arrange
            var UserId = 11;
            var query = new GetSystemsByUserIdQuery { UserId = UserId };

            var expectedSystems = new List<PnetSystemResumeDto>()
            {
                 new PnetSystemResumeDto { Id = 1, Name = "System A" },
                new PnetSystemResumeDto { Id = 2, Name = "System B" }
            };

            ResultResponse<List<PnetSystemResumeDto>> expectedResponse = expectedSystems;

            _senderMock
                .Setup(s => s.Send(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            //Act
            var result = await _controller.GetActiveSystemsByUserId(_senderMock.Object, query);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count());
            Assert.AreEqual("System A", result.Data[0].Name);
        }

        [Test]
        public async Task GetActiveSystemsByUserId_WhenSenderReturnsNull_ReturnsNull()
        {
            var query = new GetSystemsByUserIdQuery { UserId = 11 };

            var emptyResponse = ResultResponse<List<PnetSystemResumeDto>>.Ok(new List<PnetSystemResumeDto>());
            _senderMock
                .Setup(s => s.Send(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(emptyResponse);

            //Act
            var result = await _controller.GetActiveSystemsByUserId(_senderMock.Object, query);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Data);  
            Assert.IsEmpty(result.Data);

        }

        [Test]
        public void GetActiveSystemsByUserId_WhenSenderThrowsException_ThrowsException()
        {
            // Arrange
            var query = new GetSystemsByUserIdQuery { UserId = 11 }; 

            _senderMock
                .Setup(s => s.Send(query, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Simulated failure"));

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _controller.GetActiveSystemsByUserId(_senderMock.Object, query));

            Assert.That(ex.Message, Is.EqualTo("Simulated failure"));
        }


    }
}
