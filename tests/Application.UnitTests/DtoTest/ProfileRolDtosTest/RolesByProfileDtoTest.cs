using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.DtoTest.ProfileRolDtosTest
{
    [TestFixture]
    public class RolesByProfileDtoTest
    {
        [Test]
        public void Should_Create_RolesByProfileDto_With_Default_Perfil()
        {
            //Act
            var dto = new RolesByProfileDto();

            //Assert
            Assert.That(dto.Perfil, Is.Not.Null);
            Assert.That(dto.Perfil.Roles, Is.Empty);

        }

        [Test]
        public void Should_Assign_Perfil_Correctly()
        {
            //Arrange
            var dateFrom = DateTime.UtcNow.ToArgentinaTime();

            var perfil = new PerfilResumenDto { 
                Id = 1, 
                Name = "Profile",
                DateFrom = dateFrom,
                DateTo = dateFrom.AddDays(14),
                PNetSystemId = 5
            };

            //Act
            var dto = new RolesByProfileDto { 
            
                Perfil = perfil 
            };

            //Assert
            Assert.That(dto.Perfil,Is.EqualTo(perfil));
            Assert.That(dto.Perfil.Id, Is.EqualTo(1));
            Assert.That(dto.Perfil.Name, Is.EqualTo("Profile"));
            Assert.That(dto.Perfil.DateFrom, Is.EqualTo(dateFrom)); 
            Assert.That(dto.Perfil.DateTo, Is.EqualTo(dateFrom.AddDays(14)));
            Assert.That(dto.Perfil.PNetSystemId, Is.EqualTo(5));
        }
    }
}

