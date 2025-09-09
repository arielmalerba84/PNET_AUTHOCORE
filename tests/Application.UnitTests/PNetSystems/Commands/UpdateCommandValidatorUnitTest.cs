using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.CreateSystem;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using PNetAuthCoreService.Domain.Entities;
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
        private Mock<IUnitOfWork> _mockUnitOfWork;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _validator = new UpdateSystemCommandValidator(_mockRepository.Object);
            _mockUnitOfWork = new Mock<IUnitOfWork>();
        }

        [Test]
        public async Task Validate_WithValidCommand_ShouldNotHaveValidationErrors()
        {


            // Arrange
            var systemId = 1;
            var existingSystem = new PnetSystem
            {
                Id = systemId,
                Name = "Old Name",
                Description = "Old Description",
                IsEnabled = false
            };

            var command = new UpdateSystemCommand
            {
                Id = systemId,
                //  Name = "New Name",
                Description = "New Description",

                IsEnabled = true,

            };

            _mockRepository.Setup(x => x.GetByIdAsync(systemId))
                .ReturnsAsync(existingSystem);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Arrange
            var validCommand = new UpdateSystemCommand
            {
                Id = 1,
                Name = "Valid System Name",
                Description = "Valid Description",
                SystemXApiKey ="123456789",
                SystemCode = "Code1",
                IsEnabled = true
            };

            // Act
            var result =  await _validator.TestValidateAsync(validCommand);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validate_WhenNameIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateSystemCommand
            {
                Id = 1,
                Name = "", // Nombre vacío
                IsEnabled = true
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre es obligatorio");
        }

        [Test]
        public async Task Validate_WhenNameExceedsMaxLength_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateSystemCommand
            {
                Id = 1,
                Name = new string('a', 101), // 101 caracteres
                IsEnabled = true,
                SystemXApiKey = "Code01"
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre no debe tener mas de 100 caracteres");
        }

        [Test]
        public async Task Validate_WhenDescriptionExceedsMaxLength_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateSystemCommand
            {
                Id = 1,
                Name = "Valid Name",
                Description = new string('a', 501), // 501 caracteres
                SystemXApiKey = "sdhksdjks",
                IsEnabled = true
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Description)
                  .WithErrorMessage("Description no debe tener mas de 500 caracteres");
        }

      
    }
}
