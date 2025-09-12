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
    public class InternalUserDtoUnitTest
    {
        [Test]
        public void InternalUserDto_Properties_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var dto = new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };

            // Assert
            dto.Email.Should().Be("test@example.com");
            dto.SystemCode.Should().Be("SYS001");
            dto.ProfileCode.Should().Be("PROF001");
            dto.IsInternal.Should().BeTrue();
        }

        [Test]
        public void InternalUserDto_DefaultValues_ShouldBeEmptyStrings()
        {
            // Arrange & Act
            var dto = new InternalUserDto();

            // Assert
            dto.Email.Should().BeEmpty();
            dto.SystemCode.Should().BeEmpty();
            dto.ProfileCode.Should().BeEmpty();
        }
    }
}
