using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.AuthCore.Queries.GetOneRole;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;

[TestFixture]
public class GetOneRolByIdQueryValidatorTests
{
    private Mock<IRolRepository> _rolRepositoryMock = null!;
    private GetOneRolByIdQueryValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _rolRepositoryMock = new Mock<IRolRepository>();
        _validator = new GetOneRolByIdQueryValidator(_rolRepositoryMock.Object);
    }

    [Test]
    public async Task Validator_Should_Pass_When_RolExists()
    {
        // Arrange
        int existingRolId = 1;
        _rolRepositoryMock.Setup(r => r.GetByIdAsync(existingRolId))
                          .ReturnsAsync(new Rol { RoleId = existingRolId });

        var query = new GetOneRolById { RolId = existingRolId };

        // Act
        var result = await _validator.ValidateAsync(query);

        // Assert
        Assert.IsTrue(result.IsValid);
    }

    [Test]
    public async Task Validator_Should_Fail_When_RolDoesNotExist()
    {
        // Arrange
        int nonExistingRolId = 99;
        _rolRepositoryMock.Setup(r => r.GetByIdAsync(nonExistingRolId))
                          .ReturnsAsync((Rol)null!);

        var query = new GetOneRolById { RolId = nonExistingRolId };

        // Act
        var result = await _validator.ValidateAsync(query);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Any(e => e.ErrorMessage == "El rol no existe."));
    }
}
