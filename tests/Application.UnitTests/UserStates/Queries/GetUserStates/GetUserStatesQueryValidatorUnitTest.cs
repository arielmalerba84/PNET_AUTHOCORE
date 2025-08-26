using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserStates.Queries.GetUserStates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.UserStates.Queries.GetUserStates
{
    [TestFixture]
    internal class GetUserStatesQueryValidatorUnitTest
    {
        private GetUserStatesQueryValidator _validator;
        private Mock<IUserStatesRepository> _mockRepo;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IUserStatesRepository>();
            _validator = new GetUserStatesQueryValidator(_mockRepo.Object);
        }

        [Test]
        public async Task Validator_WithValidData_ShouldPass()
        {
            // Arrange
            var validQuery = new GetUserStatesQuery
            {
                Search = "ValidSearch",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(validQuery);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validator_WithSearchOver100Chars_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetUserStatesQuery
            {
                Search = new string('a', 101),
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Search)
                .WithErrorMessage("El nombre no debe tener mas de 100 caracteres");
        }

        [Test]
        public async Task Validator_WithEmptySearch_ShouldPass()
        {
            // Arrange
            var validQuery = new GetUserStatesQuery
            {
                Search = "",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(validQuery);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.Search);
        }

        [Test]
        public async Task Validator_WithPageNumberLessThan1_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetUserStatesQuery
            {
                Search = "ValidSearch",
                PageNumber = 0,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageNumber)
                .WithErrorMessage("PageNumber at least greater than or equal to 1.");
        }

        [Test]
        public async Task Validator_WithPageSizeLessThan1_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetUserStatesQuery
            {
                Search = "ValidSearch",
                PageNumber = 1,
                PageSize = 0
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageSize)
                .WithErrorMessage("PageSize at least greater than or equal to 1.");
        }

        [Test]
        public async Task Validator_WithNegativePageNumber_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetUserStatesQuery
            {
                Search = "ValidSearch",
                PageNumber = -1,
                PageSize = 10
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageNumber)
                .WithErrorMessage("PageNumber at least greater than or equal to 1.");
        }

        [Test]
        public async Task Validator_WithNegativePageSize_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetUserStatesQuery
            {
                Search = "ValidSearch",
                PageNumber = 1,
                PageSize = -5
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidQuery);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageSize)
                .WithErrorMessage("PageSize at least greater than or equal to 1.");
        }
    }
}
