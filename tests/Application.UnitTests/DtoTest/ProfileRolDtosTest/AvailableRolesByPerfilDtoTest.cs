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
    public class AvailableRolesByPerfilDtoTest
    {
        [Test]
        public void Should_Create_AvailableRolesByPerfilDto_With_Empty_Roles()
        {
            //Act
            var dto = new AvailableRolesByPerfilDto();

            //Assert
            Assert.That(dto.Roles, Is.Not.Null);
            Assert.That(dto.Roles, Is.Empty);

        }

        [Test]
        public void Should_Assign_Roles_Correctly()
        {
            // Arrange
            var dateFrom1 = DateTime.UtcNow.ToArgentinaTime();
            var dateFrom2 = dateFrom1.AddMinutes(5); 

            var roles = new List<RolResumenDto>
            {
                new RolResumenDto { Id = 1, Name = "Role A", PNetSystemId = 2, DateFrom = dateFrom1 },
                new RolResumenDto { Id = 2, Name = "Role B", PNetSystemId = 4, DateFrom = dateFrom2 }
            };

            // Act 
            var dto = new AvailableRolesByPerfilDto
            {
                Roles = roles
            };

            // Assert
            Assert.That(dto.Roles.Count, Is.EqualTo(2));

            Assert.That(dto.Roles[0].Id, Is.EqualTo(1));
            Assert.That(dto.Roles[0].Name, Is.EqualTo("Role A"));
            Assert.That(dto.Roles[0].PNetSystemId, Is.EqualTo(2));
            Assert.That(dto.Roles[0].DateFrom, Is.EqualTo(dateFrom1));

            Assert.That(dto.Roles[1].Id, Is.EqualTo(2));
            Assert.That(dto.Roles[1].Name, Is.EqualTo("Role B"));
            Assert.That(dto.Roles[1].PNetSystemId, Is.EqualTo(4));
            Assert.That(dto.Roles[1].DateFrom, Is.EqualTo(dateFrom2));


        }
    }
}
