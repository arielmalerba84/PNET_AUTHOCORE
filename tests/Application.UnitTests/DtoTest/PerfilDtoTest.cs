using NUnit.Framework;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.DtoTest
{
    public class PerfilDtoTest
    {
        [Test]
        public void PerfilDto_Should_Set_And_Get_Properties_Correctly()
        {
            // Arrange: Crear instancia del DTO
            var dto = new PerfilDto();

            // Act: Asignar valores a las propiedades
            dto.Id = 10;
            dto.Name = "AdminProfile";
            dto.Description = "Perfil del administrador";
            dto.DateFrom = new DateTime(2025, 08, 04);
            dto.DateTo = new DateTime(2026, 08, 04);
            dto.PNetSystemId = 1;
            dto.CreatedAt = DateTime.UtcNow;
            dto.UpdateAt = DateTime.UtcNow;
<<<<<<< HEAD
            //dto.IsEnabled = true;
=======
>>>>>>> develop
            dto.IsDeleted = false;

            // Assert: Verificar que las propiedades guardan los valores correctamente
            Assert.AreEqual(10, dto.Id);
            Assert.AreEqual("AdminProfile", dto.Name);
            Assert.AreEqual("Perfil del administrador", dto.Description);
            Assert.AreEqual(new DateTime(2025, 08, 04), dto.DateFrom);
            Assert.AreEqual(new DateTime(2026, 08, 04), dto.DateTo);
            Assert.AreEqual(1, dto.PNetSystemId);
            Assert.LessOrEqual(dto.CreatedAt, DateTime.UtcNow);
            Assert.LessOrEqual(dto.UpdateAt, DateTime.UtcNow);
<<<<<<< HEAD
            //Assert.IsTrue(dto.IsEnabled);
=======
>>>>>>> develop
            Assert.IsFalse(dto.IsDeleted);
        }
    }
}
