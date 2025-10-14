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
    public class RolResumenDtoTest()
    {
        [Test]
        public void Should_Create_RolResumeDto_With_Default_Values() 
        {
            //Act
            var dto = new RolResumenDto();

            //Assert
            Assert.That(dto.Id, Is.EqualTo(0));
            Assert.That(dto.Name, Is.Null); 
            Assert.That(dto.PNetSystemId, Is.EqualTo(0));
            Assert.That(dto.DateFrom, Is.EqualTo(default(DateTime)));
            Assert.That(dto.DateTo, Is.Null);
        }

        [Test]
        public void Should_Assign_Properties_Correctly() 
        { 
            //Arrange
            var dateFrom = DateTime.UtcNow.ToArgentinaTime();
            var dateTo = dateFrom.AddDays(10);

            //Act
            var dto = new RolResumenDto()
            {
                Id = 5,
                Name = "Test", 
                PNetSystemId = 1,
                DateFrom = dateFrom,    
                DateTo = dateTo,    
            };

            //Assert
            Assert.That(dto.Id, Is.EqualTo(5));
            Assert.That(dto.Name, Is.EqualTo("Test"));
            Assert.That(dto.DateFrom,Is.EqualTo(dateFrom)); 
            Assert.That(dto.DateTo,Is.EqualTo(dateTo));  
        }
    }
}
