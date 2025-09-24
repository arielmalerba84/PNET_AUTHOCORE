using Mapster;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Application.Users.Queries.GetByNameAsync;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetByNameAsync
{
    [TestFixture]
    public class GetByNameAsyncUnitTest
    {
        private Mock<IUserRepository> _mockRepository;
        private GetByNameAsyncQueryHandler _handler;
        private Mock<IUnitOfWork> _mockUnitOfWork;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new GetByNameAsyncQueryHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }

        [Test]
        public async Task Handle_WithExistingName_ShouldReturnUsers()
        {
            // Arrange
            var userDtos = new List<UserDto>
            {
                new UserDto {
                    Id = 1,
                    UserName = "JSaenz",
                    FullName = "Juan Saenz",
                    Email = "JSaenz@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false,
                    ProfilesName = "Perfil1, Perfil2"
                }
            };

            var paginatedUserDtos = new PaginatedList<UserDto>(userDtos, 1, 1, 1);
            var perfilIds = new List<int> { 1, 2 };

            _mockRepository.Setup(x => x.GetByNameFilterAsync(
                "JSaenz",    // nameFilter
                1,           // userstateid
                perfilIds,   // perfilIds
                true,        // isInternal
                1,           // pageNumber
                10,          // pageSize
                false        // asTracking (default)
            )).ReturnsAsync(paginatedUserDtos);

            var query = new GetByNameUser
            {
                UserName = "JSaenz",
                UserStateId = 1,
                PerfilId = perfilIds,
                IsInternal = true,
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count);
            var firstUser = result.Items.First();
            Assert.AreEqual("JSaenz", firstUser.UserName);
            Assert.AreEqual(1, result.TotalCount);
            Assert.AreEqual(1, result.PageNumber);

            _mockRepository.Verify(x => x.GetByNameFilterAsync(
                "JSaenz", 1, perfilIds, true, 1, 10, false), Times.Once);
        }

        [Test]
        public async Task Handle_WithNonExistingName_ShouldReturnEmptyPaginatedResult()
        {
            // Arrange
            var nonExistingName = "NombreQueNoExiste123";
            var emptyUserDtos = new List<UserDto>();
            var emptyPaginatedUserDtos = new PaginatedList<UserDto>(emptyUserDtos, 0, 1, 0);
            var perfilIds = new List<int> { 1, 2 };

            _mockRepository.Setup(x => x.GetByNameFilterAsync(
                nonExistingName, // nameFilter
                1,               // userstateid
                perfilIds,       // perfilIds
                true,            // isInternal
                1,               // pageNumber
                10,              // pageSize
                false            // asTracking
            )).ReturnsAsync(emptyPaginatedUserDtos);

            var query = new GetByNameUser
            {
                UserName = nonExistingName,
                UserStateId = 1,
                PerfilId = perfilIds,
                IsInternal = true,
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

            _mockRepository.Verify(x => x.GetByNameFilterAsync(
                nonExistingName, 1, perfilIds, true, 1, 10, false), Times.Once);
        }

        [Test]
        public async Task Handle_WithNullPerfilId_ShouldCallRepositoryWithNullPerfilIds()
        {
            // Arrange
            var userDtos = new List<UserDto>
            {
                new UserDto {
                    Id = 1,
                    UserName = "JSaenz",
                    FullName = "Juan Saenz",
                    Email = "JSaenz@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false,
                    ProfilesName = "Perfil1, Perfil2"
                }
            };

            var paginatedUserDtos = new PaginatedList<UserDto>(userDtos, 1, 1, 1);

            _mockRepository.Setup(x => x.GetByNameFilterAsync(
                "JSaenz",    // nameFilter
                1,           // userstateid
                null,        // perfilIds (null)
                true,        // isInternal
                1,           // pageNumber
                10,          // pageSize
                false        // asTracking
            )).ReturnsAsync(paginatedUserDtos);

            var query = new GetByNameUser
            {
                UserName = "JSaenz",
                UserStateId = 1,
                PerfilId = null, // Null perfilIds
                IsInternal = true,
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count);

            _mockRepository.Verify(x => x.GetByNameFilterAsync(
                "JSaenz", 1, null, true, 1, 10, false), Times.Once);
        }

        [Test]
        public async Task Handle_WithEmptyPerfilId_ShouldCallRepositoryWithEmptyPerfilIds()
        {
            // Arrange
            var userDtos = new List<UserDto>
            {
                new UserDto {
                    Id = 1,
                    UserName = "JSaenz",
                    FullName = "Juan Saenz",
                    Email = "JSaenz@Pnet.com.ar",
                    IsInternal = true,
                    UserStatesId = 1,
                    IsRoot = false,
                    IsDeleted = false,
                    ProfilesName = "Perfil1, Perfil2"
                }
            };

            var paginatedUserDtos = new PaginatedList<UserDto>(userDtos, 1, 1, 1);
            var emptyPerfilIds = new List<int>();

            _mockRepository.Setup(x => x.GetByNameFilterAsync(
                "JSaenz",        // nameFilter
                1,               // userstateid
                emptyPerfilIds,  // perfilIds (empty)
                true,            // isInternal
                1,               // pageNumber
                10,              // pageSize
                false            // asTracking
            )).ReturnsAsync(paginatedUserDtos);

            var query = new GetByNameUser
            {
                UserName = "JSaenz",
                UserStateId = 1,
                PerfilId = emptyPerfilIds, // Empty perfilIds
                IsInternal = true,
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count);

            _mockRepository.Verify(x => x.GetByNameFilterAsync(
                "JSaenz", 1, emptyPerfilIds, true, 1, 10, false), Times.Once);
        }




    }
}
