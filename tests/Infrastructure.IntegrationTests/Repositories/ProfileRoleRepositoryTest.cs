using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class ProfileRoleRepositoryTest
    {
        // Método base para tests normales
        private ApplicationDbContext GetDbContext()
        {
            return GetDbContext(Guid.NewGuid().ToString());
        }

        // Sobrecarga para tests que comparten base (como el de concurrencia)
        private ApplicationDbContext GetDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            httpContextAccessorMock.Setup(a => a.HttpContext).Returns((HttpContext)null!);

            var context = new ApplicationDbContext(options, httpContextAccessorMock.Object);
            context.Database.EnsureCreated();
            return context;
        }

        [Test]
        public async Task AddManyAsync_ShouldInsertRoles()
        {
            var context = GetDbContext();
            var repo = new ProfileRoleRepository(context);

            var perfilRoles = new List<PerfilRol>
            {
                new PerfilRol { ProfileId = 1, RoleId = 5, CreatedAt = DateTime.UtcNow.ToArgentinaTime(), IsDeleted = false },
                new PerfilRol { ProfileId = 2, RoleId = 10, CreatedAt = DateTime.UtcNow.ToArgentinaTime(), IsDeleted = false }
            };

            var result = await repo.AddManyAsync(perfilRoles);
            result.Should().HaveCount(2);
            var dbPerfilRoles = context.PerfilRoles.ToList();
            dbPerfilRoles.Should().HaveCount(2);
        }

        [Test]
        public async Task ExistsAsync_ShouldReturnTrue_WhenActiveRoleExists()
        {
            var context = GetDbContext();
            context.PerfilRoles.Add(new PerfilRol { ProfileId = 2, RoleId = 8, CreatedAt = DateTime.UtcNow.ToArgentinaTime(), IsDeleted = false });
            await context.SaveChangesAsync();

            var repo = new ProfileRoleRepository(context);
            var exists = await repo.ExistsAsync(2, 8);
            exists.Should().BeTrue();
        }

        [Test]
        public async Task ExistsAsync_ShouldReturnFalse_WhenRoleIsDeleted()
        {
            var context = GetDbContext();
            context.PerfilRoles.Add(new PerfilRol { ProfileId = 1, RoleId = 12, CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddDays(-14), IsDeleted = true });
            await context.SaveChangesAsync();

            var repo = new ProfileRoleRepository(context);
            var exists = await repo.ExistsAsync(1, 12);
            exists.Should().BeFalse();
        }

        [Test]
        public async Task GetAvailableRolesbyProfileIdAsync_ShouldReturnUnassignedRoles()
        {
            var context = GetDbContext();

            context.PnetSystems.Add(new PnetSystem { Name = "System A", IsEnabled = true, IsDeleted = false });

            context.Roles.AddRange(
                new Rol { 
                        Id = 20, 
                        PNetSystemId = 1, 
                        Name = "Role A", 
                        Code = "TEST", 
                        CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddDays(-14), 
                        //PNetSystem = new PnetSystem { Id = 1, Name = "System A", IsEnabled = true, IsDeleted = false },
                        Description = "Testing", 
                        IsDeleted = false },

                new Rol { 
                        Id = 21, 
                        PNetSystemId = 1, 
                        Name = "Role B", 
                        Code = "PRUEBA", 
                        CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddDays(-14),
                        //PNetSystem = new PnetSystem { Id = 1, Name = "System A", IsEnabled = true, IsDeleted = false },
                        Description = "Testing", 
                        IsDeleted = false }
            );

            context.PerfilRoles.Add(new PerfilRol { ProfileId = 5, RoleId = 20, IsDeleted = false });
            await context.SaveChangesAsync();

            var repo = new ProfileRoleRepository(context);
            var result = await repo.GetAvailableRolesbyProfileIdAsync(1, 5);
            result.Should().HaveCount(1);
            result.First().Id.Should().Be(21);
        }

        [Test]
        public async Task GetRolesbyProfileIdAsync_ShouldIncludeRolAndPerfil()
        {
            var context = GetDbContext();
            var perfil = new Perfil
            {
                Id = 15,
                Name = "Perfil Test",
                PNetSystemId = 1,
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsDeleted = false
            };

            var rol = new Rol
            {
                Id = 25,
                Name = "Rol Test",
                PNetSystemId = 1,
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsDeleted = false
            };

            context.Perfiles.Add(perfil);
            context.Roles.Add(rol);
            context.PerfilRoles.Add(new PerfilRol
            {
                ProfileId = 15,
                RoleId = 25,
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsDeleted = false
            });

            await context.SaveChangesAsync();
            var repo = new ProfileRoleRepository(context);
            var result = await repo.GetRolesbyProfileIdAsync(15);
            result.Should().HaveCount(1);
            result.First().Rol.Should().NotBeNull();
            result.First().Perfil.Should().NotBeNull();
        }

        [Test]
        public async Task GetOneIncludingDeletedAsync_ShouldReturnDeletedRole()
        {
            var context = GetDbContext();
            var perfilRol = new PerfilRol { ProfileId = 99, RoleId = 300, IsDeleted = true };
            context.PerfilRoles.Add(perfilRol);
            await context.SaveChangesAsync();

            var repo = new ProfileRoleRepository(context);
            var result = await repo.GetOneIncludingDeletedAsync(_ => _.ProfileId == 99 && _.RoleId == 300);

            result.Should().NotBeNull();
            result.IsDeleted.Should().BeTrue();
        }

        //[Test]
        //public async Task AddManyAsync_ShouldThrow_WhenDuplicateAssignmentOccurs()
        //{
        //    var dbName = "TestDb_Concurrencia";

        //    var perfilRol1 = new PerfilRol
        //    {
        //        ProfileId = 100,
        //        RoleId = 200,
        //        CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
        //        IsDeleted = false
        //    };

        //    var perfilRol2 = new PerfilRol
        //    {
        //        ProfileId = 100,
        //        RoleId = 200,
        //        CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddSeconds(1), // distinta instancia, misma clave lógica
        //        IsDeleted = false
        //    };

        //    Exception? caughtException = null;

        //    var task1 = Task.Run(async () =>
        //    {
        //        var context1 = GetDbContext(dbName);
        //        var repo1 = new ProfileRoleRepository(context1);
        //        await repo1.AddManyAsync(new[] { perfilRol1 });
        //    });

        //    var task2 = Task.Run(async () =>
        //    {
        //        try
        //        {
        //            var context2 = GetDbContext(dbName);
        //            var repo2 = new ProfileRoleRepository(context2);
        //            await repo2.AddManyAsync(new[] { perfilRol2 });
        //        }
        //        catch (Exception ex)
        //        {
        //            caughtException = ex;
        //        }
        //    });

        //    await Task.WhenAll(task1, task2);

        //    caughtException.Should().NotBeNull();
        //    caughtException.Should().BeOfType<DbUpdateException>(); // más realista que ArgumentException
        //    caughtException!.Message.Should().Contain("duplicate");
        //}


    }
}
