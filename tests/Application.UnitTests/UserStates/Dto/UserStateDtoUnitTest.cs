using FluentAssertions;
using NUnit.Framework;
using PNetAuthCoreService.Application.UserStates.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.UserStates.Dto
{
    [TestFixture]
    public class UserStateDtoUnitTest
    {
        public void UserStatesDto_DataAnnotations_ShouldValidateCorrectly()
        {
            // Arrange
            var dto = new UserStatesDto
            {
                Id = 1,
                Name = "Active",
                Description = "Active user state",
                SecmanStatesId = 1,
                IsEnabled = true,
                IsDeleted = false
            };

            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            isValid.Should().BeTrue("porque todos los campos requeridos están presentes");
            results.Should().BeEmpty("porque no debería haber errores de validación");
        }

        [Test]
        public void UserStatesDto_WithEmptyName_ShouldValidateCorrectly()
        {
            // Arrange
            var dto = new UserStatesDto
            {
                Id = 1,
                Name = "", // Nombre vacío
                Description = "Active user state",
                SecmanStatesId = 1,
                IsEnabled = true,
                IsDeleted = false
            };

            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            // Depende de si tienes atributos [Required] en las propiedades
            // Si Name tiene [Required], entonces isValid debería ser false
            // Si no tiene [Required], entonces isValid debería ser true
            isValid.Should().BeTrue("porque la propiedad Name no tiene atributo [Required]");
        }

        [Test]
        public void UserStatesDto_WithNullSecmanStatesId_ShouldValidateCorrectly()
        {
            // Arrange
            var dto = new UserStatesDto
            {
                Id = 1,
                Name = "Active",
                Description = "Active user state",
                SecmanStatesId = null, // SecmanStatesId nulo
                IsEnabled = true,
                IsDeleted = false
            };

            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            isValid.Should().BeTrue("porque SecmanStatesId es nullable");
        }
    }
}
