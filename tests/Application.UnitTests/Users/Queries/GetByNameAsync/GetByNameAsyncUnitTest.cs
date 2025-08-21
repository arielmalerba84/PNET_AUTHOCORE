using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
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
        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _handler = new GetByNameAsyncQueryHandler(_mockRepository.Object);
        }



        [Test]
        public async Task Handle_WithExistingName_ShouldReturnSystem()
        {

            // Arrange
            var users = new List<User>
         {

             new User { Id = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, IsRoot = false, IsDeleted = false }
         };

            //_mockRepository.Setup(x => x.GetByNameAsync("JSaenz"))
            //              .ReturnsAsync(users);

            //var query = new GetByNameUser { UserName = "JSaenz" };

            //// Act
            //var result = await _handler.Handle(query, CancellationToken.None);

            //// Assert
            //Assert.IsTrue(result.Success);
            //Assert.AreEqual(1, result.Data.Count); // Accedemos a Data primero
            //Assert.AreEqual("JSaenz", result.Data[0].UserName);
            //_mockRepository.Verify(x => x.GetByNameAsync("JSaenz"), Times.Once);

            var paginatedUsers = new PaginatedList<User>(users, 1, 1, 1);

            _mockRepository.Setup(x => x.GetByNameAsync("JSaenz"))
                          .ReturnsAsync(users);

            _mockRepository.Setup(x => x.GetByNameFilterAsync("JSaenz", 1, 10,false))
                          .ReturnsAsync(paginatedUsers);

            var query = new GetByNameUser
            {
                UserName = "JSaenz",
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

            _mockRepository.Verify(x => x.GetByNameFilterAsync("JSaenz", 1, 10, false), Times.Once);
        }



        //[Test]
        //public async Task Handle_WithNonExistingName_ShouldReturnNull()
        //{
        //    // Arrange
        //    var nonExistingName = "NombreQueNoExiste123";
        //    var query = new GetByNameUser { UserName = nonExistingName };

        //    // Mock del repositorio: Simula que no encontró resultados
        //    _mockRepository
        //        .Setup(x => x.GetByNameAsync(nonExistingName))
        //        .ReturnsAsync(new List<User>()); // Lista vacía

        //    // Act
        //    var result = await _handler.Handle(query, CancellationToken.None);

        //    // Assert
        //    Assert.IsTrue(result.Success); // Debe ser exitoso (aunque no haya datos)
        //    Assert.IsNotNull(result.Data); // La lista existe...
        //    Assert.IsEmpty(result.Data);   // ...pero está vacía

        //    // Verifica que se llamó al repositorio con el nombre correcto
        //    _mockRepository.Verify(
        //        x => x.GetByNameAsync(nonExistingName),
        //        Times.Once
        //    );
        //}
        [Test]
        public async Task Handle_WithNonExistingName_ShouldReturnEmptyPaginatedResult()
        {
            // Arrange
            var nonExistingName = "NombreQueNoExiste123";
            var emptyUsers = new List<User>();
            var emptyPaginatedUsers = new PaginatedList<User>(emptyUsers, 0, 1, 0);

            _mockRepository.Setup(x => x.GetByNameAsync(nonExistingName))
                          .ReturnsAsync(emptyUsers);

            _mockRepository.Setup(x => x.GetByNameFilterAsync(nonExistingName, 1, 10, false))
                          .ReturnsAsync(emptyPaginatedUsers);

            var query = new GetByNameUser
            {
                UserName = nonExistingName,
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

            _mockRepository.Verify(x => x.GetByNameFilterAsync(nonExistingName, 1, 10, false), Times.Once);
        }


    }
}
