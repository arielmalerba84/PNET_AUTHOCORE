using FluentAssertions;
using NUnit.Framework;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Dto
{
    public class UserDtoUnitTest
    {


       

        [Test]
        public void PNetSystemsDto_DataAnnotations_ShouldValidateCorrectly()
        {
            // Arrange
            var dto = new UserDto

            { Id = 1, UserName = "JPerez", FullName = "Juan Perez", Email = "JPerez@Pnet.com.ar", IsInternal = true, UserStatesId = 1,  IsRoot = false, IsDeleted = false };
       


            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            isValid.Should().BeTrue("porque todos los campos requeridos están presentes");
            results.Should().BeEmpty("porque no debería haber errores de validación");
        }

    }
}
