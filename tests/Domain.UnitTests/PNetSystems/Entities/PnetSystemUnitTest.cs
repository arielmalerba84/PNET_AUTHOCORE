using FluentAssertions;
using NUnit.Framework;
using PNet.Framework.Domain.Interfaces;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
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
            public void PnetSystem_Name_WhenExceedsMaxLength_ShouldThrowException()
            {
                // Arrange
                var system = new PNetAuthCoreService.Domain.Entities.PnetSystem();
                var longName = new string('a', 101); // 101 caracteres (máximo es 100)

                // Act & Assert
                FluentActions.Invoking(() => system.Name = longName)
                    .Should().Throw<ArgumentException>();
            }

            [Test]
            public void PnetSystem_SystemXApiKey_WhenNull_ShouldThrowException()
            {
                // Arrange
                var system = new PnetSystem();

                // Act & Assert
                FluentActions.Invoking(() => system.SystemXApiKey = null!)
                    .Should().Throw<ArgumentNullException>();
            }

            [Test]
            public void PnetSystem_WithSameId_ShouldBeEqual()
            {
                var system1 = new PnetSystem { SystemId = 1 };
                var system2 = new PnetSystem { SystemId = 1 };

                system1.Should().BeEquivalentTo(system2);
            }


            [Test]
            public void PnetSystem_RequiredProperties_ShouldNotBeNullOrEmpty()
            {
                // Arrange
                var system = new PnetSystem();

                // Act & Assert
                system.Invoking(s => s.Name = null!)
                    .Should().Throw<ArgumentNullException>("porque Name es obligatorio");

                system.Invoking(s => s.SystemXApiKey = null!)
                    .Should().Throw<ArgumentNullException>("porque SystemXApiKey es obligatorio");
            }


            [Test]
            public void PnetSystem_WhenUpdated_ShouldSetUpdateAt()
            {
                // Arrange
                var system = new PnetSystem();
                var initialUpdateAt = system.UpdateAt;

                // Act
                system.Name = "Sistema Actualizado";

                // Assert
                system.UpdateAt.Should()
                    .NotBeNull("porque se modificó una propiedad")
                    .And.BeAfter(system.CreatedAt, "porque la actualización debe ser después de la creación");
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
