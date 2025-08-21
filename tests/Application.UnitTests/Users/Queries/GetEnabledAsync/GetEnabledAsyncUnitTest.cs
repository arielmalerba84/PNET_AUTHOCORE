using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetEnabledAsync;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetEnabledAsync
{
    [TestFixture]
    public class GetEnabledAsyncUnitTest
    {

        //private Mock<IUserRepository> _mockRepository;
        //private GetEnabledAsyncQueryHandler _handler;

        //[SetUp]
        //public void Setup()
        //{
        //    _mockRepository = new Mock<IUserRepository>();
        //    _handler = new GetEnabledAsyncQueryHandler(_mockRepository.Object);
        //}

        //[Test]
        //public async Task Handle_WithEnabledTrue_ShouldReturnEnabledUsers()
        //{
        //    // Arrange
        //    var enabledUsers = new List<User>
        //    {
        //         new User { Id = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, IsRoot = false, IsDeleted = false },
        //          new User { Id = 2, UserName = "JGomez", FullName = "Jose Gomez", Email = "JGomez@Pnet.com.ar", IsInternal = true, UserStatesId = 1, IsRoot = false, IsDeleted = false }
               
        //    };

        //    _mockRepository.Setup(x => x.GetEnabledAsync(true))
        //        .ReturnsAsync(enabledUsers);

        //    var query = new GetEnabledUser { IsEnabled = true };

        //    // Act
        //    var result = await _handler.Handle(query, CancellationToken.None);

        //    // Assert
        //    Assert.IsTrue(result.Success);
        //    Assert.AreEqual(2, result.Data.Count);
        //    _mockRepository.Verify(x => x.GetEnabledAsync(true), Times.Once);
        //}



        //[Test]
        //public async Task Handle_WithEnabledFalse_ShouldReturnDisabledSystems()
        //{
        //    // Arrange
        //    var disabledUsers = new List<User>
        //    {
                
        //         new User { Id = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, IsRoot = false, IsDeleted = false }
        //    };

        //    _mockRepository.Setup(x => x.GetEnabledAsync(false))
        //        .ReturnsAsync(disabledUsers);

        //    var query = new GetEnabledUser { IsEnabled = false };

        //    // Act
        //    var result = await _handler.Handle(query, CancellationToken.None);

        //    // Assert
        //    Assert.IsTrue(result.Success);
        //    Assert.AreEqual(1, result.Data.Count);
        //    _mockRepository.Verify(x => x.GetEnabledAsync(false), Times.Once);
        //}

       

    }
}
