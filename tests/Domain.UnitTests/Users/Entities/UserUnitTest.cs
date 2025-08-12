using FluentAssertions;
using NUnit.Framework;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.Users.Entities
{

    [TestFixture]
    public class UserUnitTest
    {


        [Test]
        public void User_DefaultValues_ShouldBeCorrect()
        {

            var user  = new User
            {
                IsEnabled = true,
                CreatedAt = DateTime.UtcNow
            };

            user.IsDeleted.Should().BeFalse();
            user.UserId.Should().Be(0); // Default para int
            user.FullName.Should().BeEmpty();
            user.Email.Should().BeEmpty();
            user.UserName.Should().BeEmpty();
            user.UserStatesId.Should().Be(0);
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            user.UpdatedAt.Should().BeNull();
            user.IsEnabled.Should().BeTrue("porque deberia incializrse en true");
           // user.IsInternal.Should().NotBe(null);


        }
    }
}
