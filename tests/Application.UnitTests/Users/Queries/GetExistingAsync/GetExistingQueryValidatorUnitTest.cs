using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetExistingAsync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetExistingAsync
{
    [TestFixture]
    public class GetExistingQueryValidatorUnitTest
    {
        private GetExistingAsyncQueryValidator _validator;
        private Mock<IUserRepository> _mockRepository;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _validator = new GetExistingAsyncQueryValidator(_mockRepository.Object);
        }

        [Test]
        public void Validate_WhenIsDeletedIsTrue_ShouldBeValid()
        {
            // Arrange
            var query = new GetExistingUser{ IsDeleted = true };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public void Validate_WhenIsDeletedIsFalse_ShouldBeValid()
        {
            // Arrange
            var query = new GetExistingUser { IsDeleted = false };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

    }
}
