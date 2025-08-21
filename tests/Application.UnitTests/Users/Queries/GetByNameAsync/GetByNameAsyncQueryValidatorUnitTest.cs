using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetByNameAsync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetByNameAsync
{
    [TestFixture]
    public class GetByNameAsyncQueryValidatorUnitTest
    {


        private readonly GetByNameAsyncQueryValidator _validator;
        private readonly Mock<IUserRepository> _mockRepo;



        public GetByNameAsyncQueryValidatorUnitTest()
        {
            _mockRepo = new Mock<IUserRepository>();
            _validator = new GetByNameAsyncQueryValidator(_mockRepo.Object);
        }


        [Test]
        public async Task Validator_WithValidName_ShouldPass()
        {
            // Arrange
            var validQuery = new GetByNameUser { UserName = "NombreVálido" ,PageNumber=1,PageSize=10};

            // Act & Assert
            var result = await _validator.TestValidateAsync(validQuery);

            result.ShouldNotHaveAnyValidationErrors(); // No debe tener errores
        }


        [Test]
        public async Task Validator_WithNameOver100Chars_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetByNameUser { UserName = new string('a', 101) };

            // Act & Assert
            var result = await _validator.TestValidateAsync(invalidQuery);

            result.ShouldHaveValidationErrorFor(x => x.UserName) // Debe fallar en Name
                .WithErrorMessage("El nombre no debe tener mas de 100 caracteres");
        }


        [Test]
        public async Task Validator_WithEmptyName_ShouldFail()
        {
            // Arrange
            var invalidQuery = new GetByNameUser { UserName = "" };

            // Act & Assert
            var result = await _validator.TestValidateAsync(invalidQuery);

            result.ShouldHaveValidationErrorFor(x => x.UserName) // Debe fallar en Name
                .WithErrorMessage("El nombre es obligatorio");
        }
        

    }
}
