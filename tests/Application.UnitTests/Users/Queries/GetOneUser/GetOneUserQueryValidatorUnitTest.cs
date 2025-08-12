using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetOneUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetOneUser
{
    [TestFixture]
    public class GetOneUserQueryValidatorUnitTest
    {
        private readonly GetOneUserQueryValidator _validator;
        private readonly Mock<IUserRepository> _mockRepository;

        public GetOneUserQueryValidatorUnitTest()
        {
            _mockRepository = new Mock<IUserRepository>();
            _validator = new GetOneUserQueryValidator(_mockRepository.Object);
        }

        [Test]
        public async Task Validate_WhenSystemIdIsValid_ShouldPassValidation()
        {
            // Arrange
            var query = new GetOneUserQuery { UserId = 1 };

            _mockRepository.Setup(x => x.GetByIdAsync(1))
                     .ReturnsAsync(new User());



            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validate_WhenSystemIdIsZero_ShouldFailValidation()
        {
            // Arrange
            var query = new GetOneUserQuery { UserId = 0 };

            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.UserId)
                  .WithErrorMessage("El campo ID es obligatorio");
        }

        [Test]
        public async Task Validate_WhenSystemIdIsNegative_ShouldFailValidation()
        {
            // Arrange
            var query = new GetOneUserQuery { UserId = -1 };

            // Act
            var result = await _validator.TestValidateAsync(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.UserId);
        }



    }
}
