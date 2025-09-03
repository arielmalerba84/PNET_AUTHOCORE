using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class UserPNetSystemRepositoryTest
    {
        private ApplicationDbContext _context;
        private UserPNetSystemRepository _repository;
        private static int _idCounter = 1; // 🔹 para IDs únicos

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // nueva DB para cada test
                .Options;

            // Mock del HttpContextAccessor
            var mockAccessor = new Mock<IHttpContextAccessor>();
            mockAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext());

            _context = new ApplicationDbContext(options, mockAccessor.Object);
            _repository = new UserPNetSystemRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // 🔹 Método helper para IDs únicos
        private int NextId() => _idCounter++;

        public async Task SeedUserSystemAsync(
            int userId,
            string perfilName,
            bool systemEnabled = true,
            bool systemDeleted = false,
            bool userSystemDeleted = false,
            bool profileDeleted = false)
        {
            var system = new PnetSystem
            {
                Id = NextId(),
                Name = $"System_{NextId()}",
                IsEnabled = systemEnabled,
                IsDeleted = systemDeleted
            };

            var userSystem = new UserPnetSystem
            {
                Id = NextId(),
                UserId = userId,  // 🔹 antes faltaba esto
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsDeleted = userSystemDeleted,
                PNetSystem = system
            };

            var profile = new Perfil
            {
                Id = NextId(),
                Name = perfilName
            };

            var userProfile = new UserPNetSystemProfile
            {
                Id = NextId(),
                UserPNetSystemId = userSystem.Id,
                UserPnetSystem = userSystem,
                Perfil = profile,
                IsDeleted = profileDeleted
            };

            _context.PnetSystems.Add(system);
            _context.userPnetSystems.Add(userSystem);
            _context.userPNetSystemProfiles.Add(userProfile);
            await _context.SaveChangesAsync();
        }

        [Test]
        public async Task Should_Return_System_When_Admin_And_System_Enabled()
        {
            await SeedUserSystemAsync(100, "AdminProfile");

            var result = await _repository.GetActiveSystemsByUserIdAsync(100);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result.Single().IsEnabled, Is.True);
        }

        [Test]
        public async Task Should_Return_System_When_Root_And_System_Enabled()
        {
            await SeedUserSystemAsync(200, "RootProfile");

            var result = await _repository.GetActiveSystemsByUserIdAsync(200);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result.Single().Name, Does.Contain("System_"));
        }

        [Test]
        public async Task Should_Return_Empty_When_System_Disabled()
        {
            await SeedUserSystemAsync(300, "AdminProfile", systemEnabled: false);

            var result = await _repository.GetActiveSystemsByUserIdAsync(300);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_System_Deleted()
        {
            await SeedUserSystemAsync(400, "AdminProfile", systemDeleted: true);

            var result = await _repository.GetActiveSystemsByUserIdAsync(400);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_UserSystem_IsDeleted()
        {
            await SeedUserSystemAsync(500, "AdminProfile", userSystemDeleted: true);

            var result = await _repository.GetActiveSystemsByUserIdAsync(500);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_Profile_IsDeleted()
        {
            await SeedUserSystemAsync(600, "AdminProfile", profileDeleted: true);

            var result = await _repository.GetActiveSystemsByUserIdAsync(600);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Empty_When_UserId_DoesNotMatch()
        {
            await SeedUserSystemAsync(700, "AdminProfile");

            var result = await _repository.GetActiveSystemsByUserIdAsync(999); // 🔹 distinto userId

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task Should_Return_Only_Enabled_Admin_Systems_When_Multiple_Exist()
        {
            // válido
            await SeedUserSystemAsync(800, "AdminProfile", systemEnabled: true);
            // deshabilitado
            await SeedUserSystemAsync(800, "AdminProfile", systemEnabled: false);
            // perfil distinto
            await SeedUserSystemAsync(800, "UserProfile", systemEnabled: true);

            var result = await _repository.GetActiveSystemsByUserIdAsync(800);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result.Single().Name, Does.Contain("System_"));
        }
    }
}
