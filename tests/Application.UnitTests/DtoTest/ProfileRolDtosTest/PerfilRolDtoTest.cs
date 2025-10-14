using NUnit.Framework;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.DtoTest.ProfileRolDtosTest
{
    [TestFixture]
    public class PerfilRolDtoTest
    {
        [Test]
        public void Should_Create_PerfilRolDto_With_Default_Values()
        {
            // Act
            var dto = new PerfilRolDto();

            // Assert
            Assert.That(dto.Id, Is.EqualTo(0));
            Assert.That(dto.ProfileId, Is.EqualTo(0));
            Assert.That(dto.Perfil, Is.Null);
            Assert.That(dto.RoleId, Is.EqualTo(0));
            Assert.That(dto.Rol, Is.Null);
            Assert.That(dto.CreatedAt, Is.EqualTo(default(DateTime)));
            Assert.That(dto.IsDeleted, Is.False);
        }

        [Test]
        public void Should_Assign_Properties_Correctly()
        {
            // Arrange
            var createdAt = DateTime.UtcNow;

            var perfil = new Perfil { Name = "User Profile" };
            var rol = new Rol { Name = "User Role" };

            // Act
            var dto = new PerfilRolDto
            {
                Id = 10,
                ProfileId = 1,
                Perfil = perfil,
                RoleId = 2,
                Rol = rol,
                CreatedAt = createdAt,
                IsDeleted = true
            };

            // Assert
            Assert.That(dto.Id, Is.EqualTo(10));
            Assert.That(dto.ProfileId, Is.EqualTo(1));
            Assert.That(dto.Perfil, Is.EqualTo(perfil));
            Assert.That(dto.RoleId, Is.EqualTo(2));
            Assert.That(dto.Rol, Is.EqualTo(rol));
            Assert.That(dto.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(dto.IsDeleted, Is.True);
        }
    }
}