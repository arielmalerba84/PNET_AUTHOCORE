using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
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
        public async Task Handle_WithExistingName_ShouldReturnSystem()
        {

            // Arrange
            var users = new List<User>
         {

             new User { Id = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, IsRoot = false, IsDeleted = false }
         };

          

            var paginatedUsers = new PaginatedList<User>(users, 1, 1, 1);

            _mockRepository.Setup(x => x.GetByNameAsync("JSaenz"))
                          .ReturnsAsync(users);

            _mockRepository.Setup(x => x.GetByNameFilterAsync("JSaenz", 1,1, 10,false))
                          .ReturnsAsync(paginatedUsers);

            var query = new GetByNameUser
            {
                UserName = "JSaenz",
                StatusId = 1,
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

            _mockRepository.Verify(x => x.GetByNameFilterAsync("JSaenz", 1, 1, 10, false), Times.Once);
        }



       
        [Test]
        public async Task Handle_WithNonExistingName_ShouldReturnEmptyPaginatedResult()
        {
            // Arrange
            var nonExistingName = "NombreQueNoExiste123";
            var emptyUsers = new List<User>();
            var emptyPaginatedUsers = new PaginatedList<User>(emptyUsers, 0, 1, 0);

            _mockRepository.Setup(x => x.GetByNameAsync(nonExistingName))
                          .ReturnsAsync(emptyUsers);

            _mockRepository.Setup(x => x.GetByNameFilterAsync(nonExistingName, 1,1, 10, false))
                          .ReturnsAsync(emptyPaginatedUsers);

            var query = new GetByNameUser
            {
                UserName = nonExistingName,
                StatusId= 1,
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

            _mockRepository.Verify(x => x.GetByNameFilterAsync(nonExistingName, 1,1, 10, false), Times.Once);
        }


    }
}
