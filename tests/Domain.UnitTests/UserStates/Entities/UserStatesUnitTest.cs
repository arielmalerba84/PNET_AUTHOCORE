using FluentAssertions;
using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.UserStates.Entities
{
    [TestFixture]
    public class UserStatesUnitTest
    {

        [Test]
        public void UserState_DefaultValues_ShouldBeCorrect()
        {
            // Arrange & Act
            var userState = new UserState
            {
                IsEnabled = true,
                CreatedAt = DateTime.UtcNow.ToArgentinaTime()
            };

            // Assert
            userState.Id.Should().Be(0); // Default para int
            userState.Name.Should().BeEmpty();
            userState.Description.Should().BeEmpty();
            userState.SecmanStatesId.Should().BeNull();
            userState.IsEnabled.Should().BeTrue();
            userState.IsDeleted.Should().BeFalse();
            userState.CreatedAt.Should().BeCloseTo(DateTime.UtcNow.ToArgentinaTime(), TimeSpan.FromSeconds(1));
            userState.UpdateAt.Should().BeNull();
        }

        [Test]
        public void UserState_PropertySetters_ShouldWorkCorrectly()
        {
            // Arrange
            var testDateTime = DateTime.UtcNow.ToArgentinaTime();
            var testUpdateDateTime = testDateTime.AddHours(1);

            // Act
            var userState = new UserState
            {
                Id = 1,
                Name = "Active",
                Description = "Active user state",
                SecmanStatesId = 5,
                IsEnabled = true,
                IsDeleted = false,
                CreatedAt = testDateTime,
                UpdateAt = testUpdateDateTime
            };

            // Assert
            userState.Id.Should().Be(1);
            userState.Name.Should().Be("Active");
            userState.Description.Should().Be("Active user state");
            userState.SecmanStatesId.Should().Be(5);
            userState.IsEnabled.Should().BeTrue();
            userState.IsDeleted.Should().BeFalse();
            userState.CreatedAt.Should().Be(testDateTime);
            userState.UpdateAt.Should().Be(testUpdateDateTime);
        }

        [Test]
        public void UserState_WithNullUpdateAt_ShouldBeValid()
        {
            // Arrange & Act
            var userState = new UserState
            {
                UpdateAt = null
            };

            // Assert
            userState.UpdateAt.Should().BeNull();
        }

        [Test]
        public void UserState_WithNullSecmanStatesId_ShouldBeValid()
        {
            // Arrange & Act
            var userState = new UserState
            {
                SecmanStatesId = null
            };

            // Assert
            userState.SecmanStatesId.Should().BeNull();
        }
    
}
}
