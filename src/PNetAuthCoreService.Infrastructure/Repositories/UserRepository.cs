using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public UserRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

        public IQueryable<UserState> GetAllQueryableByName(string name)
        {
            throw new NotImplementedException();
        }
       
        public async Task<User?> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.UserName.Contains(name))
                    .Include(x => x.UserPNetSystems!)
                    .ThenInclude( x => x!.UserPNetSystemProfiles)
                    .FirstOrDefaultAsync();

        }



        public async Task<PaginatedList<UserDto>> GetByNameFilterAsync(string? nameFilter = null, int? userstateid = null, List<int>? perfilid = null,
    bool? isInternal = null, int pageNumber = 1, int pageSize = 10,
    bool asTracking = false)
        {

            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;


            var userQuery = _contextDB.Users.Where(u => !u.IsDeleted);


            if (!string.IsNullOrEmpty(nameFilter))
            {
                userQuery = userQuery.Where(u =>
                    EF.Functions.Like(u.Email, $"%{nameFilter}%") ||
                    EF.Functions.Like(u.UserName, $"%{nameFilter}%") ||
                    EF.Functions.Like(u.FullName, $"%{nameFilter}%"));
            }

            if (userstateid.HasValue && userstateid.Value != 0)
            {
                userQuery = userQuery.Where(u => u.UserStatesId == userstateid.Value);
            }

            if (isInternal.HasValue)
            {
                userQuery = userQuery.Where(u => u.IsInternal == isInternal.Value);
            }


            if (perfilid != null && perfilid.Any())
            {
                userQuery = userQuery
                    .Join(_contextDB.UsersPNetSystems.Where(ups => !ups.IsDeleted),
                        u => u.Id,
                        ups => ups.UserId,
                        (u, ups) => new { User = u, UserPNetSystem = ups })
                    .Join(_contextDB.UsersPNetSystemProfiles.Where(upsp => !upsp.IsDeleted && perfilid.Contains(upsp.ProfileId)),
                        x => x.UserPNetSystem.Id,
                        upsp => upsp.UserPNetSystemId,
                        (x, upsp) => x.User)
                    .Distinct();
            }


            var totalCount = await userQuery.CountAsync();


            if (totalCount == 0)
            {
                return new PaginatedList<UserDto>(new List<UserDto>(), 0, pageNumber, pageSize);
            }


            var userIds = await userQuery
                .OrderBy(u => u.Email)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => u.Id)
                .ToListAsync();


            var usersWithProfiles = await _contextDB.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new
                {
                    User = u,
                    ProfileNames = _contextDB.UsersPNetSystems
                        .Where(ups => !ups.IsDeleted && ups.UserId == u.Id)
                        .Join(_contextDB.UsersPNetSystemProfiles.Where(upsp => !upsp.IsDeleted),
                            ups => ups.Id,
                            upsp => upsp.UserPNetSystemId,
                            (ups, upsp) => upsp)
                        .Join(_contextDB.Perfiles.Where(p => !p.IsDeleted),
                            upsp => upsp.ProfileId,
                            p => p.Id,
                            (upsp, p) => p.Name)
                        .Distinct()
                        .ToList()
                })
                .ToListAsync();


            var items = usersWithProfiles.Select(x => new UserDto
            {
                Id = x.User.Id,
                UserName = x.User.UserName,
                Email = x.User.Email,
                FullName = x.User.FullName,
                IsInternal = x.User.IsInternal,
                UserStatesId = x.User.UserStatesId,
                CreatedAt = x.User.CreatedAt,
                UpdateAt = x.User.UpdateAt,
                IsDeleted = x.User.IsDeleted,
                IsRoot = x.User.IsRoot,
                ProfilesName = string.Join(", ", x.ProfileNames)
            }).ToList();

            return new PaginatedList<UserDto>(items, totalCount, pageNumber, pageSize);
        }



        public async Task<IList<User>> GetExistingAsync(bool isDeleted)
        {
            return await _dbSet.Where(s => s.IsDeleted == isDeleted).AsNoTracking().ToListAsync();
        }

        public Task<PaginatedList<UserDto>> GetPaginatedUsersAsync(string search, int pageNumber, int pageSize, bool asTracking)
        {
            // Obtener la query base de usuarios
            var query = GetUserQuery(asTracking);

            // Aplicar filtro de búsqueda si se proporciona
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u =>
                    u.UserName.Contains(search) ||
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));
            }

            // Proyectar a UserDto usando Mapster
            var projectedQuery = query.ProjectToType<UserDto>();

            // Ordenar por nombre de usuario
            var orderedQuery = projectedQuery.OrderBy(u => u.UserName);

            // Crear y retornar la lista paginada
            return PaginatedList<UserDto>.CreateAsync(orderedQuery, pageNumber, pageSize);
        }

        public IQueryable<User> GetUserQuery(bool asTracking = false)
        {
            var a = _contextDB.Users.AsNoTracking().ToList();

            var query = _dbSet.OrderBy(x => x.UserName);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

        public async Task<bool> ExistsAsync(int userId)
        {
            return await _dbSet.AnyAsync(u => u.Id == userId && !u.IsDeleted);
        }

        public async Task<bool> ExistsByUserNameAsync(string username)
        {
            return await _dbSet.AnyAsync(u => u.UserName == username && !u.IsDeleted);
        }

        public async Task<User> AddUserWithRelationsAsync(User user)
        {

            _contextDB.Users.Add(user);
            await _contextDB.SaveChangesAsync();

            return await _contextDB.Users
                    .Include(u => u.UserPNetSystems!)
                        .ThenInclude(ups => ups.UserPNetSystemProfiles!)
                            .ThenInclude(usp => usp.Perfil)
                    .FirstAsync(u => u.Id == user.Id);

        }

        public async Task<User> DeleteUserWithRelationsAsync(int userId)
        {
            var user = await _contextDB.Users
               .Include(u => u.UserPNetSystems!)
                   .ThenInclude(ups => ups.UserPNetSystemProfiles!)
               .FirstOrDefaultAsync(u => u.Id == userId);


            user!.IsDeleted = true;
            user.UpdateAt = DateTime.UtcNow.ToArgentinaTime();

            foreach (var ups in user.UserPNetSystems!)
            {
                ups.IsDeleted = true;

                foreach (var upsp in ups.UserPNetSystemProfiles!)
                {
                    upsp.IsDeleted = true;
                }
            }

            _contextDB.Users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<List<PerfilDto>> GetUserProfilesAsync(int userId, int systemId)
        {
            return await _contextDB.UsersPNetSystems
                .Where(ups => !ups.IsDeleted &&
                             ups.UserId == userId &&
                             ups.PNetSystemId == systemId)
                .Join(_contextDB.UsersPNetSystemProfiles.Where(upsp => !upsp.IsDeleted),
                    ups => ups.Id,
                    upsp => upsp.UserPNetSystemId,
                    (ups, upsp) => upsp)
                .Join(_contextDB.Perfiles.Where(p => !p.IsDeleted),
                    upsp => upsp.ProfileId,
                    p => p.Id,
                    (upsp, p) => new PerfilDto
                    {
                        Id = p.Id,
                        Description = p.Description, // Ajusta según tu modelo
                        Name = p.Name
                    })
                .Distinct()
                .ToListAsync();
        }
    }
}
