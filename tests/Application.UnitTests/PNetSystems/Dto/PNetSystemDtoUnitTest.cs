using FluentAssertions;
using NUnit.Framework;
using PNet.Framework.Domain.Interfaces;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Dto
{
    public class PNetSystemDtoUnitTest
    {

        [Test]
        public void PnetSystemsDto_DefaultValues_ShouldBeCorrect()
        {
            // Arrange
            var dto = new PnetSystemsDto();
            var expectedCreatedAt = DateTime.UtcNow;

            // Assert
            dto.Should().NotBeNull();
            dto.IsDeleted.Should().BeFalse("porque el valor por defecto debe ser false");
            dto.SystemId.Should().Be(0, "porque es el valor por defecto para un int");
            dto.Name.Should().BeEmpty("porque se inicializa como string.Empty");
            dto.Description.Should().BeNull("porque es nullable");
            dto.SystemXApiKey.Should().BeEmpty("porque se inicializa como string.Empty");
            dto.SystemCode.Should().BeNull("porque es nullable");
            dto.CreatedAt.Should().BeCloseTo(expectedCreatedAt, TimeSpan.FromSeconds(1),
                "porque debe inicializarse con la fecha actual en UTC");
            dto.UpdateAt.Should().BeNull("porque es nullable y no se establece por defecto");
            dto.IsEnabled.Should().BeTrue("porque el valor por defecto debe ser true");
        }

        [Test]
        public void PnetSystemsDto_DataAnnotations_ShouldValidateCorrectly()
        {
            // Arrange
            var dto = new PnetSystemsDto
            {
                Name = "Test", // Requerido
                SystemXApiKey = "valid-key" // Requerido
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            isValid.Should().BeTrue("porque todos los campos requeridos están presentes");
            results.Should().BeEmpty("porque no debería haber errores de validación");
        }
        //[Test]
        //public void PnetSystemsDto_WhenNameIsEmpty_ShouldFailValidation()
        //{
        //    // Arrange
        //    var dto = new PnetSystemsDto
        //    {
        //        Name = string.Empty, // Inválido
        //        SystemXApiKey = "valid-key"
        //    };
        //    var context = new ValidationContext(dto);
        //    var results = new List<ValidationResult>();

        //    // Act
        //    var isValid = Validator.TryValidateObject(dto, context, results, true);

        //    // Assert
        //    isValid.Should().BeFalse("porque Name es requerido");
        //    results.Should().Contain(r => r.MemberNames.Contains("Name"));
        //}

        //[Test]
        //public void PnetSystemsDto_WhenNameExceedsMaxLength_ShouldFailValidation()
        //{
        //    // Arrange
        //    var dto = new PnetSystemsDto
        //    {
        //        Name = new string('a', 101), // 101 caracteres (máximo es 100)
        //        SystemXApiKey = "valid-key"
        //    };
        //    var context = new ValidationContext(dto);
        //    var results = new List<ValidationResult>();

        //    // Act
        //    var isValid = Validator.TryValidateObject(dto, context, results, true);

        //    // Assert
        //    isValid.Should().BeFalse("porque Name excede el máximo de 100 caracteres");
        //    results.Should().Contain(r => r.MemberNames.Contains("Name"));
        //}
    }
}
