using Moq;
using NUnit.Framework;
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
             
             new User { UserId = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin", IsEnabled = true, IsDeleted = false }
         };

            _mockRepository.Setup(x => x.GetByNameAsync("JSaenz"))
                          .ReturnsAsync(users);

            var query = new GetByNameUser { UserName = "JSaenz" };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.Count); // Accedemos a Data primero
            Assert.AreEqual("JSaenz", result.Data[0].UserName);
            _mockRepository.Verify(x => x.GetByNameAsync("JSaenz"), Times.Once);
        }



        [Test]
        public async Task Handle_WithNonExistingName_ShouldReturnNull()
        {
            // Arrange
            var nonExistingName = "NombreQueNoExiste123";
            var query = new GetByNameUser { UserName = nonExistingName };

            // Mock del repositorio: Simula que no encontró resultados
            _mockRepository
                .Setup(x => x.GetByNameAsync(nonExistingName))
                .ReturnsAsync(new List<User>()); // Lista vacía

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success); // Debe ser exitoso (aunque no haya datos)
            Assert.IsNotNull(result.Data); // La lista existe...
            Assert.IsEmpty(result.Data);   // ...pero está vacía

            // Verifica que se llamó al repositorio con el nombre correcto
            _mockRepository.Verify(
                x => x.GetByNameAsync(nonExistingName),
                Times.Once
            );
        }
       

    }
}
