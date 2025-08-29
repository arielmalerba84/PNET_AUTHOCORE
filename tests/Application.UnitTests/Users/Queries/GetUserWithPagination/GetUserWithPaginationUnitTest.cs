using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Application.Users.Queries.GetUserWithPagination;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetUserWithPagination
{
    [TestFixture]
    public class GetUserWithPaginationUnitTest
    {
        private Mock<IUserRepository> _mockRepository;
        private GetUserWithPaginationQueryHandler _handler;
        private  Mock<IUnitOfWork> _mockUni;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockUni = new Mock<IUnitOfWork>();
             _handler = new GetUserWithPaginationQueryHandler(_mockRepository.Object,_mockUni.Object);
        }

        [Test]
        public async Task Handle_WithExistingUsers_ShouldReturnPaginatedUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User
                {
                    Id = 1,
                    UserName = "JSaenz",
                    FullName = "Juan Saenz",
                    Email = "JSaenz@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false
                },
                new User
                {
                    Id = 2,
                    UserName = "AMartinez",
                    FullName = "Ana Martinez",
                    Email = "AMartinez@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false
                }
            };

            // Crear un PaginatedList mockeado
            var userDtos = new List<UserDto>
            {
                new UserDto
                {
                    Id = 1,
                    UserName = "JSaenz",
                    FullName = "Juan Saenz",
                    Email = "JSaenz@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false
                },
                new UserDto
                {
                    Id = 2,
                    UserName = "AMartinez",
                    FullName = "Ana Martinez",
                    Email = "AMartinez@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false
                }
            };

            var paginatedResult = new PaginatedList<UserDto>(userDtos, 2, 1, 10);

            // Mockear el método para devolver directamente el resultado paginado
            _mockRepository.Setup(x => x.GetPaginatedUsersAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
                          .ReturnsAsync(paginatedResult);

            var query = new GetUserWithPaginationQuery
            {
                Search = "",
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

            var firstUser = result.Items.First();
            Assert.AreEqual("JSaenz", firstUser.UserName);

            _mockRepository.Verify(x => x.GetPaginatedUsersAsync("", 1, 10, false), Times.Once);
        }

        [Test]
        public async Task Handle_WithNoUsers_ShouldReturnEmptyPaginatedResult()
        {
            // Arrange
            var emptyResult = new PaginatedList<UserDto>(new List<UserDto>(), 0, 1, 10);

            _mockRepository.Setup(x => x.GetPaginatedUsersAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
                          .ReturnsAsync(emptyResult);

            var query = new GetUserWithPaginationQuery
            {
                Search = "",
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

            _mockRepository.Verify(x => x.GetPaginatedUsersAsync("", 1, 10, false), Times.Once);
        }
    }
}
