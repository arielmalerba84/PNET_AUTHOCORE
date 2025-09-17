using FluentAssertions;
using NUnit.Framework;
using PNetAuthCoreService.Application.Users.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Dto
{
    [TestFixture]
    public class CreateUserResponseDtoUnitTest
    {
        [Test]
        public void CreateUserResponseDto_Properties_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var dto = new CreateUserResponseDto
            {
                UserId = 123,
                Message = "User created successfully",
                Success = true
            };

            // Assert
            dto.UserId.Should().Be(123);
            dto.Message.Should().Be("User created successfully");
            dto.Success.Should().BeTrue();
        }

        [Test]
        public void CreateUserResponseDto_DefaultValues_ShouldBeSetCorrectly()
        {
            // Arrange & Act
            var dto = new CreateUserResponseDto();

            // Assert
            dto.UserId.Should().Be(0);
            dto.Message.Should().BeEmpty();
            dto.Success.Should().BeFalse();
        }
    }
}
