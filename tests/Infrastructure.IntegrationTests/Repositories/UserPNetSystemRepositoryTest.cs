using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class UserPNetSystemRepositoryTest
    {
        private ApplicationDbContext _context;
        private UserPNetSystemRepository _repository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // cada test con DB limpia
                .Options;

            var mockAccessor = new Mock<IHttpContextAccessor>();
            mockAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext());

            _context = new ApplicationDbContext(options, mockAccessor.Object);
            _repository = new UserPNetSystemRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        private async Task SeedUserSystemAsync(
            int userId,
            string perfilName,
            bool systemEnabled = true,
            bool systemDeleted = false,
            bool userSystemDeleted = false,
            bool profileDeleted = false,
            string roleCode = "DUMMY_ROLE",  // nuevo parámetro para roles
            bool roleDeleted = false         // control de borrado de rol
        )
        {
            // 1️ Crear System
            var system = new PNetSystem
            {
                Name = $"System_{Guid.NewGuid()}",
                IsEnabled = systemEnabled,
                IsDeleted = systemDeleted,
                CreatedAt = DateTime.UtcNow
            };
            _context.PNetSystems.Add(system);

            // 2️ Crear UserSystem
            var userSystem = new UserPnetSystem
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = userSystemDeleted,
                PNetSystemId = system.Id
            };
            _context.UsersPNetSystems.Add(userSystem);

            // 3️ Crear Perfil
            var profile = new Perfil
            {
                Name = perfilName,
                Description = $"Perfil para {perfilName}",
                PNetSystemId = system.Id,
                DateFrom = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = profileDeleted
            };
            _context.Perfiles.Add(profile);

            // 4️ Crear UserSystemProfile solo si todos los elementos activos
            if (!systemDeleted && !userSystemDeleted && !profileDeleted)
            {
                var userProfile = new UserPNetSystemProfile
                {
                    UserPNetSystemId = userSystem.Id,
                    ProfileId = profile.Id,
                    DateFrom = DateTime.UtcNow,
                    AssignmentDate = DateTime.UtcNow,
                    IsDeleted = false
                };
                _context.UsersPNetSystemProfiles.Add(userProfile);
            }

            // 5️ Crear Rol
            var rol = new Rol
            {
                Code = roleCode
            };
            _context.Roles.Add(rol);


            // 6️ Crear PerfilRol
            var perfilRol = new PerfilRol
            {
                ProfileId = profile.Id,
                RoleId = rol.Id,
                IsDeleted = roleDeleted
            };
            _context.PerfilRoles.Add(perfilRol);

            await _context.SaveChangesAsync(); // guarda todo junto
        }



        // ===================== TESTS =====================

        [Test]
        public async Task Should_Return_System_When_Admin_And_System_Enabled()
        {
            await SeedUserSystemAsync(100, "Admin");
            var result = await _repository.GetActiveSystemsByUserIdAsync(100);
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task Should_Return_System_When_Root_And_System_Enabled()
        {
            await SeedUserSystemAsync(200, "Root");
            var result = await _repository.GetActiveSystemsByUserIdAsync(200);
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task Should_Return_Empty_When_System_Disabled()
        {
            await SeedUserSystemAsync(300, "Admin", systemEnabled: false);
            var result = await _repository.GetActiveSystemsByUserIdAsync(300);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_System_Deleted()
        {
            await SeedUserSystemAsync(400, "Admin", systemDeleted: true);
            var result = await _repository.GetActiveSystemsByUserIdAsync(400);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_UserSystem_IsDeleted()
        {
            await SeedUserSystemAsync(500, "Admin", userSystemDeleted: true);
            var result = await _repository.GetActiveSystemsByUserIdAsync(500);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_Profile_IsDeleted()
        {
            await SeedUserSystemAsync(600, "Admin", profileDeleted: true);
            var result = await _repository.GetActiveSystemsByUserIdAsync(600);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_UserId_DoesNotMatch()
        {
            await SeedUserSystemAsync(700, "Admin");
            var result = await _repository.GetActiveSystemsByUserIdAsync(999);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Only_Enabled_Admin_Systems_When_Multiple_Exist()
        {
            await SeedUserSystemAsync(800, "Admin", systemEnabled: true);
            await SeedUserSystemAsync(800, "Admin", systemEnabled: false);
            await SeedUserSystemAsync(800, "UserProfile", systemEnabled: true);

            var result = await _repository.GetActiveSystemsByUserIdAsync(800);
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GetUserRoleCodesAsync_ReturnsRoles_WhenActive()
        {
            await SeedUserSystemAsync(100, "Admin", roleCode: "ADMIN_ROLE");
            var sytemId = _context.PNetSystems.First().Id;

            var result = await _repository.GetUserRoleCodesAsync(100, sytemId);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result, Does.Contain("ADMIN_ROLE"));
        }

        [Test]
        public async Task GetUserRoleCodesAsync_ReturnsEmpty_WhenRoleDeleted()
        {
            await SeedUserSystemAsync(1100, "Admin", roleCode: "DELETED_ROLE", roleDeleted: true);
            var systemId = _context.PNetSystems.First().Id;

            var result = await _repository.GetUserRoleCodesAsync(1100, systemId);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetUserRoleCodesAsync_ReturnsEmpty_WhenProfileDeleted()
        {
            await SeedUserSystemAsync(1200, "Admin", profileDeleted: true, roleCode: "SHOULD_NOT_RETURN");
            var systemId = _context.PNetSystems.First().Id;

            var result = await _repository.GetUserRoleCodesAsync(1200, systemId);

            Assert.That(result, Is.Empty);
        }

    }

}