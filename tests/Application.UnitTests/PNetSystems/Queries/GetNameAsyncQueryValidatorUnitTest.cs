using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetByNameAsync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetNameAsyncQueryValidatorUnitTest
    {
        private readonly GetByNameAsyncQueryValidator _validator;
        private readonly Mock<IPnetSystemRepository> _mockRepo;

        public GetNameAsyncQueryValidatorUnitTest()
        {
            _mockRepo = new Mock<IPnetSystemRepository>();
            _validator = new GetByNameAsyncQueryValidator(_mockRepo.Object);
        }

        [Test]
        public async Task Validator_WithValidName_ShouldPass()
        {
            // Arrange
            var validQuery = new GetByNameAsync { Name = "NombreVálido" };

            // Act & Assert
            var result = await _validator.TestValidateAsync(validQuery);

            result.ShouldNotHaveAnyValidationErrors(); // No debe tener errores
        }

        [Test]
        public async Task Validator_WithNameOver100Chars_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetByNameAsync { Name = new string('a', 101) };

            // Act & Assert
            var result = await _validator.TestValidateAsync(invalidQuery);

            result.ShouldHaveValidationErrorFor(x => x.Name) // Debe fallar en Name
                .WithErrorMessage("El nombre no debe tener mas de 100 caracteres");
        }

        [Test]
        public async Task Validator_WithEmptyName_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetByNameAsync { Name = "" };

            // Act & Assert
            var result = await _validator.TestValidateAsync(invalidQuery);

            result.ShouldHaveValidationErrorFor(x => x.Name) // Debe fallar en Name
                .WithErrorMessage("El nombre es obligatorio");
        }

    }
}
