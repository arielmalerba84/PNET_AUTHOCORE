using Moq;
using NUnit.Framework;
using FluentValidation.TestHelper;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetExistingSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetExistingSystemQueryValidatorUnitTest
    {

        private GetExistingSystemQueryValidator _validator;
        private Mock<IPnetSystemRepository> _mockRepository;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _validator = new GetExistingSystemQueryValidator(_mockRepository.Object);
        }

        [Test]
        public void Validate_WhenIsDeletedIsTrue_ShouldBeValid()
        {
            // Arrange
            var query = new GetExistingSystems { IsDeleted = true };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public void Validate_WhenIsDeletedIsFalse_ShouldBeValid()
        {
            // Arrange
            var query = new GetExistingSystems { IsDeleted = false };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

       

    }
}
