using Microsoft.AspNetCore.Mvc.Diagnostics;
using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.UserPNETSystems.Entities
{
    [TestFixture]
    public class UserPnetSystemTest
    {
        [Test]
        public void CreateUserPnetSystem_ShouldAssignPropertiesCorrectly()
        {
            //Arrange

            var createdAt = DateTime.UtcNow.ToArgentinaTime();
            var UserPnetSystem = new UserPnetSystem
            {
                UserId = 1,
                PNetSystemId = 10,
                CreatedAt = createdAt,
                IsDeleted = false,
            };

            //Act & Assert
            Assert.AreEqual(1, UserPnetSystem.UserId);
            Assert.AreEqual(10, UserPnetSystem.PNetSystemId);
            Assert.AreEqual(createdAt, UserPnetSystem.CreatedAt);
            Assert.IsFalse(UserPnetSystem.IsDeleted);

            // Inicialización por defecto
            Assert.IsNotNull(UserPnetSystem.PNetSystem);
            Assert.IsNotNull((UserPnetSystem.User));


        }

        [Test]
        public void Should_Mark_UserPnetSystem_As_Deleted()
        {
            //Arrange
            var userPnetSystem = new UserPnetSystem { IsDeleted = false };

            //Act
            userPnetSystem.IsDeleted = true;

            //Assert
            Assert.IsTrue(userPnetSystem.IsDeleted);
        }

        [Test]
        public void Should_Create_UserPnetSystem_With_DefaultValues()
        {
            //Act
            var userPnetSystem = new UserPnetSystem();

            //Assert
            Assert.That(userPnetSystem.UserId, Is.EqualTo(0));
            Assert.That(userPnetSystem.PNetSystemId, Is.EqualTo(0));
            Assert.That(userPnetSystem.UserId, Is.EqualTo(0));
            Assert.IsNotNull(userPnetSystem.User);
            Assert.IsNotNull(userPnetSystem.PNetSystem);
            Assert.That(userPnetSystem.CreatedAt, Is.EqualTo(default(DateTime)));
        }
    }
}
