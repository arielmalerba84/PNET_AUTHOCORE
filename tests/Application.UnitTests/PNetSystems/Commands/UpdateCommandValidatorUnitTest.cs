using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Commands
{
    [TestFixture]
    public class UpdateCommandValidatorUnitTest
    {

        private UpdateSystemCommandValidator _validator;
        private Mock<IPnetSystemRepository> _mockRepository;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _validator = new UpdateSystemCommandValidator(_mockRepository.Object);
        }

        [Test]
        public void Validate_WithValidCommand_ShouldNotHaveValidationErrors()
        {
            // Arrange
            var validCommand = new UpdateSystemCommand
            {
                SystemId = 1,
                Name = "Valid System Name",
                Description = "Valid Description",
                SystemXApiKey ="123456789",
                SystemCode = "Code1",
                IsEnabled = true
            };

            // Act
            var result = _validator.TestValidate(validCommand);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public void Validate_WhenNameIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateSystemCommand
            {
                SystemId = 1,
                Name = "", // Nombre vacío
                IsEnabled = true
            };

            // Act
            var result = _validator.TestValidate(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre es obligatorio");
        }

        [Test]
        public void Validate_WhenNameExceedsMaxLength_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateSystemCommand
            {
                SystemId = 1,
                Name = new string('a', 101), // 101 caracteres
                IsEnabled = true
            };

            // Act
            var result = _validator.TestValidate(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre no debe tener mas de 100 caracteres");
        }

        [Test]
        public void Validate_WhenDescriptionExceedsMaxLength_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateSystemCommand
            {
                SystemId = 1,
                Name = "Valid Name",
                Description = new string('a', 501), // 501 caracteres
                IsEnabled = true
            };

            // Act
            var result = _validator.TestValidate(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Description)
                  .WithErrorMessage("Description no debe tener mas de 500 caracteres");
        }

      
    }
}
