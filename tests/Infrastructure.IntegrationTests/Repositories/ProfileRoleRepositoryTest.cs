using FluentAssertions;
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
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Repositories
{
    [TestFixture]
    public class ProfileRoleRepositoryTest
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var httpContextAccesorMock = new Mock<IHttpContextAccessor>();
            httpContextAccesorMock.Setup(a => a.HttpContext).Returns((HttpContext)null!);

            var context = new ApplicationDbContext(options, httpContextAccesorMock.Object);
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
                new PerfilRol { ProfileId = 1, RoleId = 5,CreatedAt = DateTime.UtcNow.ToArgentinaTime(), IsDeleted =false },
                new PerfilRol { ProfileId = 2, RoleId = 10,CreatedAt = DateTime.UtcNow.ToArgentinaTime(), IsDeleted =false }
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
            context.PerfilRoles.Update(new PerfilRol { ProfileId = 1, RoleId = 12, CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddDays(-14), IsDeleted = true });
            await context.SaveChangesAsync();

            var rep = new ProfileRoleRepository(context);
            var exist = await rep.ExistsAsync(1, 12);
            exist.Should().BeFalse();

        }

        [Test]
        public async Task GetAvailableRolesbyProfileIdAsync_ShouldReturnUnassignedRoles()
        {
            var context = GetDbContext();
            context.Roles.AddRange(
                 new Rol { Id = 20, PNetSystemId = 1, Name = "Role A", Code = "TEST", CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddDays(-14), Description = "Testing", IsDeleted = false },
                 new Rol { Id = 21, PNetSystemId = 1, Name = "Role B", Code = "PRUEBA", CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddDays(-14), Description = "Testing", IsDeleted = false }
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
            var pefilRol = new PerfilRol { ProfileId = 99, RoleId = 300, IsDeleted = true };
            context.PerfilRoles.Add(pefilRol);
            await context.SaveChangesAsync();

            var repo = new ProfileRoleRepository(context);
            var result = await repo.GetOneIncludingDeletedAsync(_ => _.ProfileId == 99 && _.RoleId == 300);

            result.Should().NotBeNull();
            result.IsDeleted.Should().BeTrue();     
        }
    }
}
