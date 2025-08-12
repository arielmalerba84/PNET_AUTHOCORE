using MediatR;
using Moq;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Commands.DeleteUser;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Application.Users.Queries.GetOneUser;
using PNetAuthCoreService.Application.Users.Queries.GetUserWithPagination;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.FunctionalTests.Users.Controller
{
    [TestFixture]
    public class UserControllerUnitTest
    {
        private UserController _controller;
        private Mock<ISender> _mockSender;

        [SetUp]
        public void SetUp()
        {
            _mockSender = new Mock<ISender>();
            _controller = new UserController();

        }


        [Test]
        public async Task GetOneUser_ShouldReturnSystem()
        {
            // Arrange
            var expectedUser = new UserDto { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = true, IsDeleted = false };
            var query = new GetOneUserQuery { UserId = 1 };

            _mockSender.Setup(x => x.Send(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<UserDto>.Ok(expectedUser));




            // Act
            var result = await _controller.GetUser(_mockSender.Object, query);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(expectedUser);
            _mockSender.Verify(x => x.Send(query, It.IsAny<CancellationToken>()), Times.Once);
        }



        [Test]
        public async Task GetAllWithPagination_ShouldReturnPaginatedList()
        {
            // Arrange
            var systems = new List<UserDto>
            {
              new UserDto  { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = true, IsDeleted = false },
                new UserDto { UserId = 2, UserName = "System 2" }
            };

            var paginatedList = new PaginatedList<UserDto>(systems, 2, 1, 10);
            var query = new GetUserWithPagination { PageNumber = 1, PageSize = 10 };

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
        public async Task CreateUser_ShouldReturnSystemId()
        {
            
            var command = new CreateUserCommand
            {
                UserName = "NewUser",
                FullName = "New User",
                Email = "newuser@pnet.com",
                IsInternal = true,
                UserStatesId = 1,
                Perfiles = "Standard"

            };

            var expectedUserDto = new UserDto
            {
                UserId = 1,  
                UserName = command.UserName,
                FullName = command.FullName,
                Email = command.Email,
                IsInternal = command.IsInternal,
                UserStatesId = command.UserStatesId,
                Perfiles = command.Perfiles

            };

            _mockSender.Setup(x => x.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<UserDto>.Ok(expectedUserDto));

            // Act
            var result = await _controller.CreateUser(_mockSender.Object, command);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().NotBeNull();
            result.Data.UserId.Should().Be(1);
            _mockSender.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }



        [Test]
        public async Task UpdateUser_ShouldReturnSystemId()
        {
            // Arrange
            var command = new UpdateUserCommand { UserId = 1, Email = "user@pnet.com" };
            var expectedDto = new UserDto { UserId = 1, Email = "user@pnet.com" };

            _mockSender.Setup(x => x.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<UserDto>.Ok(expectedDto));

            // Act
            var result = await _controller.UpdateUser(_mockSender.Object, command);

            // Assert
            result.Should().NotBeNull();
            result.Data.UserId.Should().Be(expectedDto.UserId);
            _mockSender.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }


        [Test]
        public async Task DeleteSystem_ShouldReturnSystemId()
        {
            // Arrange
            var command = new DeleteUserCommand { UserId = 1 };
            var expectedDto = new UserDto { UserId = 1, Email = "user@pnet.com" };

            _mockSender.Setup(x => x.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<UserDto>.Ok(expectedDto));


            // Act
            var result = await _controller.DeleteUser(_mockSender.Object, command);

            // Assert
            result.Should().NotBeNull();
            result.Data.UserId.Should().Be(expectedDto.UserId);
            _mockSender.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }



        /* 

       

        

        

        

        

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
*/

    }
}
