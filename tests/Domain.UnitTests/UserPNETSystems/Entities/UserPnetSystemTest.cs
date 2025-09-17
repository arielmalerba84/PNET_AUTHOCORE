using Microsoft.AspNetCore.Mvc.Diagnostics;
using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.UserPNetSystems.Entities
{
    [TestFixture]
    public class UserPNetSystemTest
    {
    
        [Test]
        public void CreateUserPNetSystem_ShouldAssignPropertiesCorrectly()
        {
            // Arrange
            var createdAt = DateTime.UtcNow;
            var UserPNetSystem = new UserPNetSystem
            {
                UserId = 1,
                PNetSystemId = 10,
                CreatedAt = createdAt,
                IsDeleted = false,
            };

            // Act & Assert
            Assert.AreEqual(1, UserPNetSystem.UserId);
            Assert.AreEqual(10, UserPNetSystem.PNetSystemId);
            Assert.AreEqual(createdAt, UserPNetSystem.CreatedAt);
            Assert.IsFalse(UserPNetSystem.IsDeleted);

            // Propiedades de navegación pueden ser null al crear el objeto vacío
            Assert.That(UserPNetSystem.User, Is.Null);
            Assert.That(UserPNetSystem.PNetSystem, Is.Null);
        }

        [Test]
        public void Should_Mark_UserPNetSystem_As_Deleted()
        {
            //Arrange
            var UserPNetSystem = new UserPNetSystem { IsDeleted = false };

            //Act
            UserPNetSystem.IsDeleted = true;

            //Assert
            Assert.IsTrue(UserPNetSystem.IsDeleted);
        }
        [Test]
        public void Should_Create_UserPNetSystem_With_DefaultValues()
        {
            // Act
            var UserPNetSystem = new UserPNetSystem();

            // Assert valores primitivos
            Assert.That(UserPNetSystem.UserId, Is.EqualTo(0));
            Assert.That(UserPNetSystem.PNetSystemId, Is.EqualTo(0));
            Assert.That(UserPNetSystem.CreatedAt, Is.EqualTo(default(DateTime)));
            Assert.IsFalse(UserPNetSystem.IsDeleted);

            // Propiedades de navegación pueden ser null
            Assert.That(UserPNetSystem.User, Is.Null);
            Assert.That(UserPNetSystem.PNetSystem, Is.Null);
        }
    }
}
