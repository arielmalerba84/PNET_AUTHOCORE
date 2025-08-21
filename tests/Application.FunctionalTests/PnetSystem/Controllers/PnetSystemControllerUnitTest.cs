using MediatR;
using Moq;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.PnetSystems.Commands.CreateSystem;
using PNetAuthCoreService.Application.PnetSystems.Commands.DeleteSystem;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetOneSystem;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetSystemsWithPagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.FunctionalTests.PnetSystem.Controllers
{
    [TestFixture]
    public class PnetSystemControllerUnitTest
    {
        private PnetSystemController _controller;
        private Mock<ISender> _mockSender;

        [SetUp]
        public void Setup()
        {
            _mockSender = new Mock<ISender>();
            _controller = new PnetSystemController();
        }

        [Test]
        public async Task GetOneSystem_ShouldReturnSystem()
        {
            // Arrange
            var expectedSystem = new PnetSystemsDto { Id = 1, Name = "Test System" };
            var query = new GetOneSystem { SystemId = 1 };

            _mockSender.Setup(x => x.Send(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PnetSystemsDto>.Ok(expectedSystem));

            // Act
            var result = await _controller.Getsystems(_mockSender.Object, query);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(expectedSystem);
            _mockSender.Verify(x => x.Send(query, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetAllWithPagination_ShouldReturnPaginatedList()
        {
            // Arrange
            var systems = new List<PnetSystemsDto>
            {
                new PnetSystemsDto { Id = 1, Name = "System 1" },
                new PnetSystemsDto { Id = 2, Name = "System 2" }
            };

            var paginatedList = new PaginatedList<PnetSystemsDto>(systems, 2, 1, 10);
            var query = new GetSystemsWithPagination { PageNumber = 1, PageSize = 10 };

            _mockSender.Setup(x => x.Send(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedList);

            // Act
            var result = await _controller.GetAllWithPagination(_mockSender.Object, query);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);
            _mockSender.Verify(x => x.Send(query, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task CreateSystem_ShouldReturnSystemId()
        {
            // Arrange
            var command = new CreateSystemCommand { Name = "New System" };
            var expectedId = 1;

            _mockSender.Setup(x => x.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<int>.Ok(expectedId));

            // Act
            var result = await _controller.CreateSystem(_mockSender.Object, command);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().Be(expectedId);
            _mockSender.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task UpdateSystem_ShouldReturnSystemId()
        {
            // Arrange
<<<<<<< HEAD
            var command = new UpdateSystemCommand { Id = 1, Name = "Updated System" };
            var expectedDto = new PnetSystemsDto { Id = 1, Name = "Updated System" };
=======
            var command = new UpdateSystemCommand { SystemId = 1, Name = "Updated System" };
            var expectedDto = new PnetSystemsDto {  Id = 1, Name = "Updated System" };
>>>>>>> develop

            _mockSender.Setup(x => x.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PnetSystemsDto>.Ok(expectedDto));

            // Act
            var result = await _controller.UpdateSystem(_mockSender.Object, command);

            // Assert
            result.Should().NotBeNull();
            result.Data.Id.Should().Be(expectedDto.Id);
            _mockSender.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task DeleteSystem_ShouldReturnSystemId()
        {
            // Arrange
            var command = new DeleteSystemCommand { SystemId = 1 };
            var expectedDto = new PnetSystemsDto { Id = 1, Name = "Delete System" };

            _mockSender.Setup(x => x.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PnetSystemsDto>.Ok(expectedDto));


            // Act
            var result = await _controller.UpdateSystem(_mockSender.Object, command);

            // Assert
            result.Should().NotBeNull();
            result.Data.Id.Should().Be(expectedDto.Id);
            _mockSender.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Methods_ShouldReturnBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            var command = new CreateSystemCommand();
            _mockSender.Setup(x => x.Send(It.IsAny<IRequest<ResultResponse<int>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Test error"));

            // Act
            Func<Task> act = async () => await _controller.CreateSystem(_mockSender.Object, command);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Test error");
        }
    }
}
