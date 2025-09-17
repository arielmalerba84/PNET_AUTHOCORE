using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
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

        public async Task<IList<User>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.UserName.Contains(name)).AsNoTracking().ToListAsync();
        }

        //public async Task<PaginatedList<User>> GetByNameFilterAsync(string nameFilter, int userstateid,int perfilid, int pageNumber, int pageSize, bool asTracking = false)
        //{


        //    var query = _dbSet.Where(s => !s.IsDeleted);


        //    if (!string.IsNullOrEmpty(nameFilter))
        //    {
        //        query = query.Where(s => EF.Functions.Like(s.UserName, $"%{nameFilter}%"));
        //    }


        //    if (userstateid != 0)
        //    {
        //        query = query.Where(s => s.UserStatesId == userstateid);
        //    }

        //    if (perfilid != 0)
        //    {
        //        query = query.Where(s => s.Perfiles != null && s.Perfiles.Contains(perfilid));
        //    }



        //    query = asTracking ? query.AsTracking() : query.AsNoTracking();


        //    var totalCount = await query.CountAsync();


        //    var items = await query
        //        .OrderBy(s => s.UserName)
        //        .Skip((pageNumber - 1) * pageSize)
        //        .Take(pageSize)
        //        .ToListAsync();

        //    return new PaginatedList<User>(items, totalCount, pageNumber, pageSize);
        //}
        public async Task<PaginatedList<UserDto>> GetByNameFilterAsync(string nameFilter, int userstateid, List<int>? perfilid,bool isInternal,int pageNumber, int pageSize, bool asTracking = false)
        {
            // Consulta base para usuarios
            var userQuery = _contextDB.Users.Where(u => !u.IsDeleted);

            // Aplicar filtros básicos
            if (!string.IsNullOrEmpty(nameFilter))
            {
                userQuery = userQuery.Where(u => EF.Functions.Like(u.Email, $"%{nameFilter}%"));
            }

            if (userstateid != 0)
            {
                userQuery = userQuery.Where(u => u.UserStatesId == userstateid);
            }

            
            
               userQuery = userQuery.Where(u => u.IsInternal == isInternal);


            // Si hay filtro por perfil, hacemos join con las tablas relacionadas
            if (perfilid != null && perfilid.Any())
            {
                userQuery = userQuery
                    .Join(_contextDB.UserPNetSystems.Where(ups => !ups.IsDeleted),
                        u => u.Id,
                        ups => ups.UserId,
                        (u, ups) => new { User = u, UserPNetSystem = ups })
                   // .Join(_contextDB.UserPNetSystemProfiles.Where(upsp => !upsp.IsDeleted && upsp.ProfileId == perfilid),
                   .Join(_contextDB.UserPNetSystemProfiles.Where(upsp => !upsp.IsDeleted && perfilid.Contains(upsp.ProfileId)),
                        x => x.UserPNetSystem.Id,
                        upsp => upsp.UserPNetSystemId,
                        (x, upsp) => x.User)
                    .Distinct();
            }

            // Contamos el total de registros
            var totalCount = await userQuery.CountAsync();

            // Obtenemos los IDs de los usuarios después de aplicar los filtros
            var userIds = await userQuery
                .OrderBy(u => u.Email)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => u.Id)
                .ToListAsync();

            // Obtenemos los usuarios con sus perfiles
            var usersWithProfiles = await _contextDB.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new
                {
                    User = u,
                    ProfileNames = _contextDB.UserPNetSystems
                        .Where(ups => !ups.IsDeleted && ups.UserId == u.Id)
                        .Join(_contextDB.UserPNetSystemProfiles.Where(upsp => !upsp.IsDeleted),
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

            // Mapeamos a UserDto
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

        //public Task<PaginatedList<UserDto>> GetPaginatedUsersAsync(string search, int perfilid, int userstateid, int pageNumber, int pageSize, bool asTracking)
        //{
        //    var query = GetUserQuery(asTracking);

        //    // Aplicar filtro de búsqueda si se proporciona
        //    if (!string.IsNullOrWhiteSpace(search))
        //    {
        //        query = query.Where(u =>
        //            u.UserName.Contains(search) ||
        //            u.FullName.Contains(search) ||
        //            u.Email.Contains(search));
        //    }

        //    // Proyectar a UserDto usando Mapster
        //    var projectedQuery = query.ProjectToType<UserDto>();

        //    // Ordenar por nombre de usuario
        //    var orderedQuery = projectedQuery.OrderBy(u => u.UserName);

        //    // Crear y retornar la lista paginada
        //    return PaginatedList<UserDto>.CreateAsync(orderedQuery, pageNumber, pageSize);
        //}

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


    }
}
