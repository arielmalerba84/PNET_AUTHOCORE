using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Domain.Entities;
using System;

namespace PNetauthCoreService.Domain.UnitTests.ProfileRoles.Entities
{
    [TestFixture]
    public class PerfilRolTest
    {
        [Test]
        public void Should_Create_PerfilRol_With_Valid_Properties()
        {
            //Arrange

            var perfilRol = new PerfilRol
            {
                Id = 1,
                ProfileId = 10,
                RoleId = 20,
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsDeleted = false,
            };

            //Assert
            Assert.AreEqual(1, perfilRol.Id);
            Assert.AreEqual(10, perfilRol.ProfileId);
            Assert.AreEqual(20, perfilRol.RoleId);
            Assert.IsNotNull(perfilRol.CreatedAt);
            Assert.IsFalse(perfilRol.IsDeleted);
        }

        [Test]
        public void Should_Mark_PerfilRol_As_Deleted()
        {
            //Arrange
            var perfilRol = new PerfilRol
            {
                IsDeleted = false,
            };

            //Act
            perfilRol.IsDeleted = true;
            
            //Assert
            Assert.IsTrue(perfilRol.IsDeleted); 
        }

        [Test]
        public void Should_Create_PerfilRol_With_DefaultValues() 
        {
            //Act
            var perfilRol = new PerfilRol();

            //Assert
            Assert.That(perfilRol.ProfileId, Is.EqualTo(0));
            Assert.That(perfilRol.RoleId, Is.EqualTo(0));
            Assert.That(perfilRol.Perfil, Is.Null);
            Assert.That(perfilRol.Rol, Is.Null);
            Assert.That(perfilRol.CreatedAt, Is.EqualTo(default (DateTime)));
            Assert.That(perfilRol.IsDeleted, Is.False);
        
        }

        [Test]  
        public void Should_Link_Perfil_And_Rol_To_PerfilRol()
        {
            //Arrange
            var pefil = new Perfil { Id = 1, Name = "Admin" };
            var rol = new Rol { Id = 2, Name = "Manager" };

            var perfilRol = new PerfilRol
            {
                Perfil = pefil,
                Rol = rol
            };

            //Assert
            Assert.AreEqual("Admin", perfilRol.Perfil.Name);
            Assert.AreEqual("Manager", perfilRol.Rol.Name);
        }

        [Test]
        public void Should_Assign_Properties_Correctly()
        {
            // Arrange
            var createdAt = DateTime.UtcNow.ToArgentinaTime();

            var perfil = new Perfil { Name = "Admin Profile" };
            var rol = new Rol { Name = "Admin Role" };

            // Act
            var perfilRol = new PerfilRol
            {
                ProfileId = 1,
                Perfil = perfil,
                RoleId = 2,
                Rol = rol,
                CreatedAt = createdAt,
                IsDeleted = true
            };

            // Assert
            Assert.That(perfilRol.ProfileId, Is.EqualTo(1));
            Assert.That(perfilRol.Perfil, Is.EqualTo(perfil));
            Assert.That(perfilRol.RoleId, Is.EqualTo(2));
            Assert.That(perfilRol.Rol, Is.EqualTo(rol));
            Assert.That(perfilRol.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(perfilRol.IsDeleted, Is.True);
        }
    }
}
