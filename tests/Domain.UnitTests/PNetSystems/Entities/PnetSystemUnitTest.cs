using FluentAssertions;
using NUnit.Framework;
using PNet.Framework.Domain.Interfaces;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PNetauthCoreService.Domain.UnitTests.PnetSystems.Entities
{
    public class PnetSystemUnitTest
    {
        [TestFixture]
        public class PnetSystemTests
        {
            [Test]
            public void PnetSystem_DefaultValues_ShouldBeCorrect()
            {
                // Arrange
                var system = new PnetSystem();

                // Assert
                system.IsDeleted.Should().BeFalse();
                system.SystemId.Should().Be(0); // Default para int
                system.Name.Should().BeEmpty();
                system.Description.Should().BeNull();
                system.SystemXApiKey.Should().BeEmpty();
                system.SystemCode.Should().BeNull();
                system.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
                system.UpdateAt.Should().BeNull();
                system.IsEnabled.Should().BeTrue();
            }








            [Test]
            public void PnetSystem_SystemCode_WhenValid_ShouldNotThrow()
            {
                // Arrange
                var system = new PnetSystem();
                const string validCode = "SYS-001";

                // Act
                system.SystemCode = validCode;

                // Assert
                system.SystemCode.Should().Be(validCode);
            }


          



        }
    }
}
