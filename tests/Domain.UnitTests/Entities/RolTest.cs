using NUnit.Framework;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.Entities
{
    [TestFixture]
    public class RolTest
    {
        [Test]
        public void Rol_Should_Set_And_Get_Properties_Correctly()
        {
            // Arrange
            var rol = new Rol();

            // Act
            rol.Id = 5;
            rol.Name = "UserAdmin";
            rol.Description = "Administracion de usuarios";
            rol.DateFrom = new DateTime(2025, 1, 1);
            rol.DateTo = null;
            rol.PNetSystemId = 2;
            rol.CreatedAt = DateTime.UtcNow;
            rol.UpdateAt = null;
<<<<<<< HEAD
           // rol.IsEnabled = true;
=======
>>>>>>> develop
            rol.IsDeleted = false;

            // Assert
            Assert.AreEqual(5, rol.Id);
            Assert.AreEqual("UserAdmin", rol.Name);
            Assert.AreEqual("Administracion de usuarios", rol.Description);
            Assert.AreEqual(new DateTime(2025, 1, 1), rol.DateFrom);
            Assert.IsNull(rol.DateTo);
            Assert.AreEqual(2, rol.PNetSystemId);
            Assert.LessOrEqual(rol.CreatedAt, DateTime.UtcNow);
            Assert.IsNull(rol.UpdateAt);
<<<<<<< HEAD
           // Assert.IsTrue(rol.IsEnabled);
=======
>>>>>>> develop
            Assert.IsFalse(rol.IsDeleted);
        }
    }
}