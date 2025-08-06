using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Role.Commands.DeleteRol;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.UnitTests.Repositories
{
    public class RolRepositoryTests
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
        public async Task GetAllQueryableByName_ReturnsMatchingRoles()
        {
            var context = GetDbContext();

            context.Roles.AddRange(
                new Rol
                {
                    RoleId = 1,
                    Name = "UserAdmin",
                    Description = "Administración de usuarios",
                    DateFrom = new DateTime(2025, 7, 29, 16, 14, 8, 623),
                    SystemId = 1,
                    CreatedAt = new DateTime(2025, 7, 29, 16, 14, 8, 623),
                    IsEnabled = true,
                    IsDeleted = false
                },
                new Rol
                {
                    RoleId = 2,
                    Name = "AdminDashboard",
                    Description = "Acceso al panel principal",
                    DateFrom = new DateTime(2025, 7, 29, 16, 14, 8, 623),
                    SystemId = 1,
                    CreatedAt = new DateTime(2025, 7, 29, 16, 14, 8, 623),
                    IsEnabled = true,
                    IsDeleted = false
                }
            );
            await context.SaveChangesAsync();

            var repository = new RolRepository(context);

            var result = repository.GetAllQueryableByName("Dashboard").ToList();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("AdminDashboard", result[0].Name);
        }

        [Test]
        public async Task GetByIdAsync_ReturnsCorrectRole()
        {
            var context = GetDbContext();

            var role = new Rol
            {
                RoleId = 10,
                Name = "MonitorReader",
                Description = "Lectura de métricas",
                DateFrom = DateTime.Now,
                SystemId = 2,
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = false
            };
            context.Roles.Add(role);
            await context.SaveChangesAsync();

            var repository = new RolRepository(context);

            var result = await repository.GetByIdAsync(10);

            Assert.IsNotNull(result);
            Assert.AreEqual("MonitorReader", result.Name);
        }

        [Test]
        public async Task AddAsync_AddsRoleSuccessfully()
        {
            var context = GetDbContext();
            var repository = new RolRepository(context);

            var newRole = new Rol
            {
                RoleId = 20,
                Name = "ProcessManager",
                Description = "Gestión de procesos",
                DateFrom = DateTime.Now,
                SystemId = 3,
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = false
            };

            await repository.AddAsync(newRole);
            await context.SaveChangesAsync();

            var savedRole = await context.Roles.FindAsync(20);

            Assert.IsNotNull(savedRole);
            Assert.AreEqual("ProcessManager", savedRole.Name);
        }

        [Test]
        public async Task UpdateAsync_UpdatesRoleSuccessfully()
        {
            var context = GetDbContext();

            var role = new Rol
            {
                RoleId = 30,
                Name = "SupplierPortalUser",
                Description = "Usuario de autogestión de proveedores",
                DateFrom = DateTime.Now,
                SystemId = 4,
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = false
            };
            context.Roles.Add(role);
            await context.SaveChangesAsync();

            var repository = new RolRepository(context);

            role.Description = "Actualizada descripción";

            await repository.UpdateAsync(role);
            await context.SaveChangesAsync();

            var updatedRole = await context.Roles.FindAsync(30);
            Assert.AreEqual("Actualizada descripción", updatedRole!.Description);
        }

        [Test]
        public async Task DeleteRolCommandHandler_SoftDeletesCorrectly()
        {
            // Arrange
            var context = GetDbContext();

            var rol = new Rol
            {
                RoleId = 100,
                Name = "SoftDeletable",
                Description = "Rol para soft delete",
                CreatedAt = DateTime.Now,
                DateFrom = DateTime.Now,
                SystemId = 1,
                IsEnabled = true,
                IsDeleted = false
            };
            context.Roles.Add(rol);
            await context.SaveChangesAsync();

            var rolRepository = new RolRepository(context);

            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var handler = new DeleteRolCommandHandler(rolRepository, unitOfWorkMock.Object);
            var command = new DeleteRolCommand { RolId = 100 };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            var deletedRol = await context.Roles.FindAsync(100);
            Assert.IsNotNull(deletedRol);
            Assert.IsTrue(deletedRol!.IsDeleted);
            //Assert.IsFalse(deletedRol.IsEnabled);
            Assert.AreEqual("SoftDeletable", result.Data!.Name);
        }
    }
}
