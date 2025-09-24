using NUnit.Framework;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Domain.UnitTests.UserPNETSystems.Entities
{
    [TestFixture]
    public class UserPNetSystemProfileTest
    {
        [Test]
        public void Should_Create_UserPNetSystemProfile_With_Valid_Properties()
        {
            // Arrange
            var dateFrom = DateTime.Today;
            var assignmentDate = DateTime.UtcNow;

            var profile = new UserPNetSystemProfile
            {
                UserPNetSystemId = 5,
                ProfileId = 3,
                DateFrom = dateFrom,
                DateTo = null,
                AssignmentDate = assignmentDate,
                IsDeleted = false
            };

            // Assert propiedades primarias
            Assert.AreEqual(5, profile.UserPNetSystemId);
            Assert.AreEqual(3, profile.ProfileId);
            Assert.AreEqual(dateFrom, profile.DateFrom);
            Assert.IsNull(profile.DateTo);
            Assert.AreEqual(assignmentDate, profile.AssignmentDate);
            Assert.IsFalse(profile.IsDeleted);

            // Propiedades de navegación pueden ser null
            Assert.That(profile.UserPNetSystem, Is.Null);
            Assert.That(profile.Perfil, Is.Null);
        }


        [Test]
        public void Should_Mark_UserPNetSystemProfile_As_Deleted()
        {
            // Arrange
            var profile = new UserPNetSystemProfile { IsDeleted = false };

            // Act
            profile.IsDeleted = true;

            // Assert
            Assert.IsTrue(profile.IsDeleted);
        }

        [Test]
        public void Should_Create_UserPNetSystemProfile_With_DefaultValues()
        {
            // Act
            var profile = new UserPNetSystemProfile();

            // Assert valores primitivos
            Assert.That(profile.UserPNetSystemId, Is.EqualTo(0));
            Assert.That(profile.ProfileId, Is.EqualTo(0));
            Assert.That(profile.DateFrom, Is.EqualTo(default(DateTime)));
            Assert.That(profile.DateTo, Is.Null);
            Assert.That(profile.AssignmentDate, Is.EqualTo(default(DateTime)));
            Assert.That(profile.IsDeleted, Is.False);

            // Propiedades de navegación pueden ser null al crear el objeto vacío
            Assert.That(profile.UserPNetSystem, Is.Null);
            Assert.That(profile.Perfil, Is.Null);
        }


        [Test]
        public void Should_Link_UserPnetSystem_And_Perfil_To_Profile()
        {
            // Arrange
            var userSystem = new UserPNetSystem { UserId = 1 };
            var perfil = new Perfil { Id = 2, Name = "Admin" };

            var profile = new UserPNetSystemProfile
            {
                UserPNetSystem = userSystem,
                Perfil = perfil
            };

            // Assert
            Assert.AreEqual(1, profile.UserPNetSystem.UserId);
            Assert.AreEqual("Admin", profile.Perfil.Name);
        }

        [Test]
        public void Should_Assign_All_Properties_Correctly()
        {
            // Arrange
            var userSystem = new UserPNetSystem { UserId = 10 };
            var perfil = new Perfil { Name = "Admin Profile" };
            var dateFrom = DateTime.Today;
            var dateTo = DateTime.Today.AddDays(5);
            var assignmentDate = DateTime.UtcNow;

            // Act
            var profile = new UserPNetSystemProfile
            {
                UserPNetSystemId = 1,
                UserPNetSystem = userSystem,
                ProfileId = 2,
                Perfil = perfil,
                DateFrom = dateFrom,
                DateTo = dateTo,
                AssignmentDate = assignmentDate,
                IsDeleted = true
            };

            // Assert
            Assert.AreEqual(1, profile.UserPNetSystemId);
            Assert.AreEqual(userSystem, profile.UserPNetSystem);
            Assert.AreEqual(2, profile.ProfileId);
            Assert.AreEqual(perfil, profile.Perfil);
            Assert.AreEqual(dateFrom, profile.DateFrom);
            Assert.AreEqual(dateTo, profile.DateTo);
            Assert.AreEqual(assignmentDate, profile.AssignmentDate);
            Assert.IsTrue(profile.IsDeleted);
        }
    }
}
