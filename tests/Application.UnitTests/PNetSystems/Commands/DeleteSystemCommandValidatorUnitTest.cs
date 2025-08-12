using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.DeleteSystem;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Commands
{
    [TestFixture]
    public class DeleteSystemCommandValidatorUnitTest
    {
        private DeleteSystemCommandValidator _validator;
        private Mock<IPnetSystemRepository> _mockRepository;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPnetSystemRepository>();
            _validator = new DeleteSystemCommandValidator(_mockRepository.Object);
        }

        [Test]
        public async Task Validate_WhenSystemDoesNotExist_ShouldHaveValidationError()
        {
            // Arrange
            var command = new DeleteSystemCommand { SystemId = 99 }; // ID inexistente
            _mockRepository.Setup(x => x.GetByIdAsync(99)).ReturnsAsync((PnetSystem)null!);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.SystemId)
                  .WithErrorMessage("No existe sistema con ese ID");
        }

        [Test]
        public async Task Validate_WhenIdIsZeroOrNegative_ShouldHaveValidationError()
        {
            // Arrange
            var command1 = new DeleteSystemCommand { SystemId = 0 };
            var command2 = new DeleteSystemCommand { SystemId = -1 };

            // Act
            var result1 = await _validator.TestValidateAsync(command1);
            var result2 = await _validator.TestValidateAsync(command2);

            // Assert
            result1.ShouldHaveValidationErrorFor(x => x.SystemId)
                   .WithErrorMessage("El ID debe ser mayor a cero.");

            result2.ShouldHaveValidationErrorFor(x => x.SystemId)
                   .WithErrorMessage("El ID debe ser mayor a cero.");
        }

        [Test]
        public async Task Validate_WithValidCommand_ShouldNotHaveValidationErrors()
        {
            // Arrange
            var command = new DeleteSystemCommand
            {
                SystemId = 1,
                IsDeleted = true
            };

            _mockRepository.Setup(x => x.GetByIdAsync(1))
                          .ReturnsAsync(new PnetSystem { SystemId = 1 });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

    }
}
