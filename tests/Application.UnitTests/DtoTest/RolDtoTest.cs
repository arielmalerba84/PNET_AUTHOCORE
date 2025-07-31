using NUnit.Framework;
using PNetAuthCoreService.Application.AuthCore.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.DtoTest
{
    public class RolDtoTest
    {
        [Test]
        public void RolDto_Should_Set_And_Get_Properties_Correctly()
        {
            // Arrange: Crear instancia del DTO
            var dto = new RolDto();

            // Act: Asignar valores a las propiedades
            dto.RoleId = 10;
            dto.Name = "UserAdmin";
            dto.Description = "Administracion de usuarios";
            dto.DateFrom = new DateTime(2025, 7, 30);
            dto.DateTo = new DateTime(2026, 7, 30);
            dto.SystemId = 1;
            dto.CreatedAt = DateTime.UtcNow;
            dto.UpdateAt = DateTime.UtcNow;
            dto.IsEnabled = true;
            dto.IsDeleted = false;

            // Assert: Verificar que las propiedades guardan los valores correctamente
            Assert.AreEqual(10, dto.RoleId);
            Assert.AreEqual("UserAdmin", dto.Name);
            Assert.AreEqual("Administracion de usuarios", dto.Description);
            Assert.AreEqual(new DateTime(2025, 7, 30), dto.DateFrom);
            Assert.AreEqual(new DateTime(2026, 7, 30), dto.DateTo);
            Assert.AreEqual(1, dto.SystemId);
            Assert.LessOrEqual(dto.CreatedAt, DateTime.UtcNow);
            Assert.LessOrEqual(dto.UpdateAt, DateTime.UtcNow);
            Assert.IsTrue(dto.IsEnabled);
            Assert.IsFalse(dto.IsDeleted);
        }
    }
}
