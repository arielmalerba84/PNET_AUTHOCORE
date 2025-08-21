using NUnit.Framework;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.Entities
{
    public class PerfilTest
    {
        [Test]
        public void Perfil_Should_Set_And_Get_Properties_Correctly()
        {
            // Arrange
            var perfil = new Perfil();

            // Act
            perfil.Id = 1;
            perfil.Name = "Admin Profile";
            perfil.Description = "Perfil de administrador";
            perfil.DateFrom = new DateTime(2025, 1, 1);
            perfil.DateTo = null;
            perfil.PNetSystemId = 2;
            perfil.CreatedAt = DateTime.UtcNow;
            perfil.UpdateAt = null;
<<<<<<< HEAD
            //perfil.IsEnabled = true;
=======
>>>>>>> develop
            perfil.IsDeleted = false;

            // Assert
            Assert.AreEqual(1, perfil.Id);
            Assert.AreEqual("Admin Profile", perfil.Name);
            Assert.AreEqual("Perfil de administrador", perfil.Description);
            Assert.AreEqual(new DateTime(2025, 1, 1), perfil.DateFrom);
            Assert.IsNull(perfil.DateTo);
            Assert.AreEqual(2, perfil.PNetSystemId);
            Assert.LessOrEqual(perfil.CreatedAt, DateTime.UtcNow);
            Assert.IsNull(perfil.UpdateAt);
<<<<<<< HEAD
            //Assert.IsTrue(perfil.IsEnabled);
=======
>>>>>>> develop
            Assert.IsFalse(perfil.IsDeleted);
        }
    }
}
