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


        //[Test]
        //public void UserDto_DefaultValues_ShouldBeCorrect()
        //{
        //    // Arrange
        //    var dto = new UserDto();
        //    var expectedCreatedAt = DateTime.UtcNow;

        //    //new User { UserId = 1, UserName = "JPerez",FullName="Juan Perez",Email="JPerez@Pnet.com.ar",IsInternal=true,UserStatesId=1,Perfiles="Admin", IsEnabled = true , IsDeleted = false},

        //    // Assert
        //    dto.Should().NotBeNull();
        //    dto.IsDeleted.Should().BeFalse("porque el valor por defecto debe ser false");
        //    dto.UserId.Should().Be(0, "porque es el valor por defecto para un int");
        //    dto.FullName.Should().BeEmpty("porque se inicializa como string.Empty");
        //    dto.Email.Should().BeEmpty("porque se inicializa como string.Empty");
        //   // dto.Perfiles.Should().BeNull("porque es nullable");
        //    dto.UserName.Should().BeEmpty("porque se inicializa como string.Empty");
            
        //    dto.CreatedAt.Should().BeCloseTo(expectedCreatedAt, TimeSpan.FromSeconds(1),
        //        "porque debe inicializarse con la fecha actual en UTC");
        //    dto.UpdatedAt.Should().BeNull("porque es nullable y no se establece por defecto");
        //    dto.IsEnabled.Should().BeTrue("porque el valor por defecto debe ser true");
           
        //}

        [Test]
        public void PnetSystemsDto_DataAnnotations_ShouldValidateCorrectly()
        {
            // Arrange
            var dto = new UserDto

            { Id = 1, UserName = "JPerez", FullName = "Juan Perez", Email = "JPerez@Pnet.com.ar", IsInternal = true, UserStatesId = 1,  IsRoot = false, IsDeleted = false };
         //   var expectedUser = new UserDto { Id = 1, UserName = "JSaenz", FullName = "Juan Saenz", Email = "JSaenz@Pnet.com.ar", IsInternal = true, UserStatesId = 1, IsDeleted = false, IsRoot = false };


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
