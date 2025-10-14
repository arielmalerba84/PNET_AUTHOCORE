using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Security.Queries.SecmanRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Security.Queries
{
    [TestFixture]
    public class GetSecmanRolesQueryTest
    {
    private Mock<ISecmanApiClient> _secmanApiClientMock;
    private GetSecmanRolesQueryHandler _handler;

    [SetUp]
    public void Setup()
    {
        _secmanApiClientMock = new Mock<ISecmanApiClient>();
        _handler = new GetSecmanRolesQueryHandler(_secmanApiClientMock.Object);
    }

    [Test]
    public async Task Handle_Should_Return_Success_When_Api_Returns_Roles()
    {
        // Arrange
        var expectedDto = new SecmanRolesData
        {
            Description = "User roles for app",
            RedirectUrl = "https://redirect.url",
            Roles = new List<SecmanRol>
                {
                    new SecmanRol { Id = 1, Name = "Admin" },
                    new SecmanRol { Id = 2, Name = "User" }
                }
        };

        var expectedResponse = ResultResponse<SecmanRolesData>.Ok(expectedDto);

        _secmanApiClientMock
            .Setup(c => c.GetSecmanRoles())
            .ReturnsAsync(expectedResponse);

        var query = new GetSecmanRolesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.Data);
        Assert.AreEqual("User roles for app", result.Data.Description);
        Assert.AreEqual(2, result.Data.Roles.Count);
        Assert.AreEqual("Admin", result.Data.Roles[0].Name);

        _secmanApiClientMock.Verify(c => c.GetSecmanRoles(), Times.Once);
    }

    [Test]
    public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
    {
        // Arrange
        var expectedResponse = ResultResponse<SecmanRolesData>.Failure();

        _secmanApiClientMock
            .Setup(c => c.GetSecmanRoles())
            .ReturnsAsync(expectedResponse);

        var query = new GetSecmanRolesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.Success);
        Assert.IsNull(result.Data);

        _secmanApiClientMock.Verify(c => c.GetSecmanRoles(), Times.Once);
    }
}
}