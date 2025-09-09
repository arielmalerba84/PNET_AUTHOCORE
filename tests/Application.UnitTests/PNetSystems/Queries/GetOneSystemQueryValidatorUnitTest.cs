using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetByNameAsync;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetOneSystem;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetOneSystemQueryValidatorUnitTest
    {

        private readonly GetOneSystemQueryValidator _validator;
        private readonly Mock<IPNetSystemRepository> _mockRepository;

        public GetOneSystemQueryValidatorUnitTest()
        {
            _mockRepository = new Mock<IPNetSystemRepository>();
            _validator = new GetOneSystemQueryValidator(_mockRepository.Object);
        }

        [Test]
        public async Task Validate_WhenSystemIdIsValid_ShouldPassValidation()
        {
            // Arrange
            var query = new GetOneSystem { SystemId = 1 };

            _mockRepository.Setup(x => x.GetByIdAsync(1))
                     .ReturnsAsync(new PNetSystem());



            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validate_WhenSystemIdIsZero_ShouldFailValidation()
        {
            // Arrange
            var query = new GetOneSystem { SystemId = 0 };

            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.SystemId)
                  .WithErrorMessage("Id debe ser mayor a 0");
        }

        [Test]
        public async Task Validate_WhenSystemIdIsNegative_ShouldFailValidation()
        {
            // Arrange
            var query = new GetOneSystem { SystemId = -1 };

            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.SystemId);
        }
    }
}
