using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Profile.Commands.DeleteProfile;


namespace PNetAuthCoreService.Infrastructure.UnitTests.Repositories
{
    public class PerfilRepositoryTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        [Test]
        public async Task GetAllQueryableByName_ReturnsMatchingProfiles()
        {
            var context = GetDbContext();

            context.Perfiles.AddRange(
                new Perfil
                {
                    ProfileId = 1,
                    Name = "AdminProfile",
                    Description = "Perfil de administrador",
                    DateFrom = new DateTime(2025, 7, 29, 16, 14, 8),
                    SystemId = 1,
                    CreatedAt = new DateTime(2025, 7, 29, 16, 14, 8),
                    IsEnabled = true,
                    IsDeleted = false
                },
                new Perfil
                {
                    ProfileId = 2,
                    Name = "MonitorProfile",
                    Description = "Perfil de monitoreo",
                    DateFrom = new DateTime(2025, 7, 29, 16, 14, 8),
                    SystemId = 2,
                    CreatedAt = new DateTime(2025, 7, 29, 16, 14, 8),
                    IsEnabled = true,
                    IsDeleted = false
                }
            );
            await context.SaveChangesAsync();

            var repository = new PerfilRepository(context);

            var result = repository.GetAllQueryableByName("Monitor").ToList();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("MonitorProfile", result[0].Name);
        }

        [Test]
        public async Task GetByIdAsync_ReturnsCorrectProfile()
        {
            var context = GetDbContext();

            var perfil = new Perfil
            {
                ProfileId = 10,
                Name = "MetricsProfile",
                Description = "Acceso a métricas",
                DateFrom = DateTime.Now,
                SystemId = 3,
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = false
            };
            context.Perfiles.Add(perfil);
            await context.SaveChangesAsync();

            var repository = new PerfilRepository(context);

            var result = await repository.GetByIdAsync(10);

            Assert.IsNotNull(result);
            Assert.AreEqual("MetricsProfile", result!.Name);
        }

        [Test]
        public async Task AddAsync_AddsProfileSuccessfully()
        {
            var context = GetDbContext();
            var repository = new PerfilRepository(context);

            var newPerfil = new Perfil
            {
                ProfileId = 20,
                Name = "TestProfile",
                Description = "Perfil de prueba",
                DateFrom = DateTime.Now,
                SystemId = 3,
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = false
            };

            await repository.AddAsync(newPerfil);

            var savedPerfil = await context.Perfiles.FindAsync(20);

            Assert.IsNotNull(savedPerfil);
            Assert.AreEqual("TestProfile", savedPerfil!.Name);
        }

        [Test]
        public async Task UpdateAsync_UpdatesProfileSuccessfully()
        {
            var context = GetDbContext();

            var perfil = new Perfil
            {
                ProfileId = 30,
                Name = "EditableProfile",
                Description = "Perfil para editar",
                DateFrom = DateTime.Now,
                SystemId = 2,
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = false
            };
            context.Perfiles.Add(perfil);
            await context.SaveChangesAsync();

            var repository = new PerfilRepository(context);
            perfil.Description = "Descripción actualizada";

            await repository.UpdateAsync(perfil);

            var updatedPerfil = await context.Perfiles.FindAsync(30);
            Assert.AreEqual("Descripción actualizada", updatedPerfil!.Description);
        }

        [Test]
        public async Task DeletePerfilCommandHandler_SoftDeletesCorrectly()
        {
            // Arrange
            var context = GetDbContext();

            var perfil = new Perfil
            {
                ProfileId = 100,
                Name = "SoftDeletableProfile",
                Description = "Perfil para pruebas de borrado lógico",
                DateFrom = DateTime.Now,
                CreatedAt = DateTime.Now,
                SystemId = 1,
                IsEnabled = true,
                IsDeleted = false
            };
            context.Perfiles.Add(perfil);
            await context.SaveChangesAsync();

            var perfilRepository = new PerfilRepository(context);
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var handler = new DeleteProfileCommandHandler(perfilRepository, unitOfWorkMock.Object);
            var command = new DeleteProfileCommand { ProfileId = 100 };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            var deletedPerfil = await context.Perfiles.FindAsync(100);
            Assert.IsNotNull(deletedPerfil);
            Assert.IsTrue(deletedPerfil!.IsDeleted);
            //Assert.IsFalse(deletedPerfil.IsEnabled);
            Assert.AreEqual("SoftDeletableProfile", result.Data!.Name);
        }
    }
}
