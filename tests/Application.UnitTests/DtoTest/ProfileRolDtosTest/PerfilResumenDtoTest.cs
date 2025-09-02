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
    public class PerfilResumenDtoTest
    {
        [Test]
        public void Should_Create_PerfilResumenDto_With_Default_Values() 
        { 
           //Act
           var dto = new PerfilResumenDto();

            //Assert
            Assert.That(dto.Id, Is.EqualTo(0)); 
            Assert.That(dto.Name,Is.Null);
            Assert.That(dto.PNetSystemId, Is.EqualTo(0));
            Assert.That(dto.DateFrom, Is.EqualTo(default(DateTime)));
            Assert.That(dto.DateTo, Is.Null);   
            Assert.That(dto.Roles, Is.Empty);   
           
        }

        [Test]
        public void Should_Assign_Properties_And_Roles_Correctly() 
        {
            //Arrange
            var dateFrom = DateTime.UtcNow.ToArgentinaTime();
            var role = new RolResumenDto { Id = 10, Name = "User" };

            // Act
            var dto = new PerfilResumenDto
            {
                Id = 1,
                Name = "Test Profile",
                PNetSystemId = 2,
                DateFrom = dateFrom,
                DateTo = null,
                Roles = new List<RolResumenDto> { role }
            };

            Assert.That( dto.Id, Is.EqualTo(1));
            Assert.That(dto.Name, Is.EqualTo("Test Profile"));
            Assert.That(dto.PNetSystemId,Is.EqualTo(2));
            Assert.That(dto.DateFrom, Is.EqualTo(dateFrom));    
            Assert.That(dto.DateTo, Is.Null);
            Assert.That(dto.Roles[0].Name, Is.EqualTo("User"));
        }
    }
}
