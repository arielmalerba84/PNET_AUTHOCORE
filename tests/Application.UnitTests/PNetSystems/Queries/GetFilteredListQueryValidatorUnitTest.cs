using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetFilteredList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    [TestFixture]
    public class GetFilteredListQueryValidatorUnitTest
    {
        private GetFilteredListQueryValidator _validator;
        private Mock<IPNetSystemRepository> _mockRepo;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IPNetSystemRepository>();
            _validator = new GetFilteredListQueryValidator(_mockRepo.Object);
        }

        [Test]
        public async Task Validator_WithValidData_ShouldPass()
        {
            // Arrange
            var validQuery = new GetFilteredList
            {
                Name = "ValidName",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(validQuery);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validator_WithNameOver100Chars_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetFilteredList
            {
                Name = new string('a', 101),
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name)
                .WithErrorMessage("El nombre no debe tener mas de 100 caracteres.");
        }

        [Test]
        public async Task Validator_WithEmptyName_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetFilteredList
            {
                Name = "",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name)
                .WithErrorMessage("El nombre es obligatorio.");
        }

        [Test]
        public async Task Validator_WithPageNumberLessThan1_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetFilteredList
            {
                Name = "ValidName",
                PageNumber = 0,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageNumber)
                .WithErrorMessage("PageNumber debe ser mayor igual a 1.");
        }

        [Test]
        public async Task Validator_WithPageSizeLessThan1_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetFilteredList
            {
                Name = "ValidName",
                PageNumber = 1,
                PageSize = 0
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageSize)
                .WithErrorMessage("PageSize debe ser mayor igual a 1.");
        }

        [Test]
        public async Task Validator_WithNegativePageNumber_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetFilteredList
            {
                Name = "ValidName",
                PageNumber = -1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageNumber)
                .WithErrorMessage("PageNumber debe ser mayor igual a 1.");
        }

        [Test]
        public async Task Validator_WithNegativePageSize_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetFilteredList
            {
                Name = "ValidName",
                PageNumber = 1,
                PageSize = -5
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageSize)
                .WithErrorMessage("PageSize debe ser mayor igual a 1.");
        }
    }
}
