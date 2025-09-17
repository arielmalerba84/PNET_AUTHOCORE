using FluentAssertions;
using NUnit.Framework;
using PNetAuthCoreService.Application.Common.Enums;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Users.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Dto
{
    [TestFixture]
    public class SecmanUserVerificationResultDtoUnitTest
    {
        [Test]
        public void SecmanUserVerificationResult_Properties_ShouldWorkCorrectly()
        {
            // Arrange
            var secmanUser = new SecmanUserDto(); // Assuming SecmanUserDto exists

            // Act
            var result = new SecmanUserVerificationResult
            {
                Action = SecmanUserAction.CreateInBothSystems,
                User = secmanUser,
                ErrorMessage = "Test error"
            };

            // Assert
            result.Action.Should().Be(SecmanUserAction.CreateInBothSystems);
            result.User.Should().Be(secmanUser);
            result.ErrorMessage.Should().Be("Test error");
        }

        [Test]
        public void SecmanUserVerificationResult_DefaultValues_ShouldBeNull()
        {
            // Arrange & Act
            var result = new SecmanUserVerificationResult();

            // Assert
            result.User.Should().BeNull();
            result.ErrorMessage.Should().BeNull();
        }
    }
}


