using FluentAssertions;
using NUnit.Framework;
using PNetAuthCoreService.Application.Users.Dto.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Dto
{
    [TestFixture]
    public class ExternalUserDtoUnitTest
    {
        [Test]
        public void ExternalUserDto_Properties_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var dto = new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001",
                Name = "John",
                LastName = "Doe"
            };

            // Assert
            dto.Email.Should().Be("test@example.com");
            dto.SystemCode.Should().Be("SYS001");
            dto.ProfileCode.Should().Be("PROF001");
            dto.Name.Should().Be("John");
            dto.LastName.Should().Be("Doe");
            dto.IsInternal.Should().BeFalse();
        }

        [Test]
        public void ExternalUserDto_DefaultValues_ShouldBeEmptyStrings()
        {
            // Arrange & Act
            var dto = new ExternalUserDto();

            // Assert
            dto.Email.Should().BeEmpty();
            dto.SystemCode.Should().BeEmpty();
            dto.ProfileCode.Should().BeEmpty();
            dto.Name.Should().BeEmpty();
            dto.LastName.Should().BeEmpty();
        }
    }
}
