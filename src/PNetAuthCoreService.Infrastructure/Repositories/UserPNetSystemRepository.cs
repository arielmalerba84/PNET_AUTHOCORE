using Microsoft.EntityFrameworkCore;
using PNet.Framework.Helpers.Utilities;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class UserPNetSystemRepository : BaseRepository<UserPNetSystem>, IUserPNetSystemRepository
    {

        protected readonly ApplicationDbContext _contextDB;
        public UserPNetSystemRepository(ApplicationDbContext context) : base(context)
        {
            _contextDB = context;
        }



        public async Task<IList<PNetSystem>> GetActiveSystemsByUserIdAsync(int userId)
        {

            // Obtener los perfiles activos del usuario
            var systems = await _contextDB.UsersPNetSystemProfiles
                .Include(usp => usp.UserPNetSystem)
                    .ThenInclude(us => us!.PNetSystem)
                .Include(usp => usp.Perfil)
                .Where(usp =>
                    !usp.IsDeleted &&
                    usp.UserPNetSystem != null &&
                    !usp.UserPNetSystem.IsDeleted &&
                    usp.UserPNetSystem.PNetSystem != null &&
                    !usp.UserPNetSystem.PNetSystem.IsDeleted &&
                    usp.UserPNetSystem.PNetSystem.IsEnabled &&
                    usp.UserPNetSystem.UserId == userId &&
                    usp.Perfil != null
                )
                .Select(usp => usp.UserPNetSystem!.PNetSystem!)
                .ToListAsync();

            return systems;

        }

        public async Task<List<string>> GetUserRoleCodesAsync(int userId, int PntSystemId)
        {
            var nowArgentina = DateTime.UtcNow.ToArgentinaTime();

            var rolesCodes = await _contextDB.UsersPNetSystemProfiles
                .Where(usp => !usp.IsDeleted &&
                              usp.UserPNetSystem!.UserId == userId &&
                              usp.UserPNetSystem!.PNetSystemId == PntSystemId &&
                              !usp.Perfil!.IsDeleted &&
                              (usp.DateTo == null || usp.DateTo > nowArgentina))
                .SelectMany(usp => usp.Perfil!.PerfilRoles!)
                .Where(pr => !pr.IsDeleted)
                .Select(pr => pr.Rol!.Code)
                .ToListAsync();

            return rolesCodes;

        }

        public async Task<IList<Perfil>> GetActiveProfilesByUserIdAsync(int userId, int pnetSystemId)
        {
            var nowArgentina = DateTime.UtcNow.ToArgentinaTime();

            var perfiles = await _contextDB.UsersPNetSystemProfiles
                .Include(usp => usp.Perfil)
                .Where(usp => !usp.IsDeleted &&
                              usp.UserPNetSystem!.UserId == userId &&
                              usp.UserPNetSystem.PNetSystemId == pnetSystemId &&
                              usp.UserPNetSystem.PNetSystem!.IsEnabled &&
                              usp.Perfil != null &&
                              !usp.Perfil.IsDeleted &&
                              usp.Perfil.PNetSystemId == pnetSystemId &&
                              (usp.DateTo == null || usp.DateTo > nowArgentina))
                .Select(usp => usp.Perfil!)
                .Distinct()
                .AsNoTracking()
                .ToListAsync();

            return perfiles;
        }

        public async Task<IList<string>> GetProfileNameByUserIdAsync(int userId, int pnetSystemId)
        {
            var nowArgentina = DateTime.UtcNow.ToArgentinaTime();

            var perfiles = await _contextDB.UsersPNetSystemProfiles
                .Include(usp => usp.Perfil)
                .Where(usp => !usp.IsDeleted &&
                              usp.UserPNetSystem!.UserId == userId &&
                              usp.UserPNetSystem.PNetSystemId == pnetSystemId &&
                              usp.UserPNetSystem.PNetSystem!.IsEnabled &&
                              usp.Perfil != null &&
                              !usp.Perfil.IsDeleted &&
                              usp.Perfil.PNetSystemId == pnetSystemId &&
                              (usp.DateTo == null || usp.DateTo > nowArgentina))
                .Select(usp => usp.Perfil!.Name)
                .Distinct()
                .AsNoTracking()
                .ToListAsync();

            return perfiles;
        }

        public async Task<List<Perfil>> GetAvailableProfilesForUserAsync(int userId, int systemId)
        {
            var now = DateTime.UtcNow.ToArgentinaTime();

            // IDs de perfiles que ya tiene el usuario en este sistema
            var assignedProfileIds = await _contextDB.UsersPNetSystemProfiles
                .Where(up => !up.IsDeleted
                    && up.UserPNetSystem!.UserId == userId
                    && up.UserPNetSystem.PNetSystemId == systemId
                    && (up.DateTo == null || up.DateTo > now))
                                    .Select(up => up.ProfileId)
                                    .ToListAsync();

            // Perfiles del sistema que no están asignados al usuario
            var availableProfiles = await _contextDB.Perfiles
                .Where(p => !p.IsDeleted
                    && p.PNetSystemId == systemId
                    && (p.DateTo == null || p.DateTo > now)
                    && !assignedProfileIds.Contains(p.Id))
                                    .ToListAsync();

            return availableProfiles;
        }

        public IQueryable<UserPNetSystem> GetAllQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<UserPNetSystem> AddUserSystemWithProfilesAsync(int userId, int pnetSystemId, List<int> profileIds)
        {
            var now = DateTime.UtcNow.ToArgentinaTime();

            var userSystem = new UserPNetSystem
            {
                UserId = userId,
                PNetSystemId = pnetSystemId,
                CreatedAt = now,
                IsDeleted = false,
                UserPNetSystemProfiles = profileIds.Select(pid => new UserPNetSystemProfile
                {
                    ProfileId = pid,
                    DateFrom = now,
                    AssignmentDate = now,
                    IsDeleted = false
                }).ToList()
            };

            _contextDB.UsersPNetSystems.Add(userSystem);
            await _contextDB.SaveChangesAsync();

            return await _contextDB.UsersPNetSystems
                .Include(us => us.PNetSystem)
                .Include(us => us.UserPNetSystemProfiles!)
                    .ThenInclude(usp => usp.Perfil)
                .FirstAsync(us => us.Id == userSystem.Id);
        }
        //ultimo cambio
        public IQueryable<UserPNetSystemProfile> GetUsersFilteredQueryable(int? userId, int? pnetSystemId, int? profileId, string? search, bool? isInternal, int? userStateId)
        {
            var query = _contextDB.UsersPNetSystemProfiles
                .Include(usp => usp.Perfil)
                .Include(usp => usp.UserPNetSystem)
                    .ThenInclude(us => us!.User)
                .Include( p => p.Perfil)
                .Where(usp =>
                    !usp.IsDeleted &&
                    !usp.UserPNetSystem!.IsDeleted &&
                    !usp.UserPNetSystem.User!.IsDeleted &&
                    !usp.Perfil!.IsDeleted); // <-- filtramos los perfiles borrados

            //  Filtrar por userId
            if (userId.HasValue)
                query = query.Where(usp => usp.UserPNetSystem!.User!.Id == userId.Value);

            //  Filtrar por sistema
            if (pnetSystemId.HasValue)
                query = query.Where(usp => usp.UserPNetSystem!.PNetSystemId == pnetSystemId.Value);

            //  Filtrar por perfil
            if (profileId.HasValue)
                query = query.Where(usp => usp.ProfileId == profileId.Value);

            //  Búsqueda flexible (fullname, username o email)
            if (!string.IsNullOrEmpty(search))
            {
                string searchLower = search.ToLower();
                query = query.Where(usp =>
                    usp.UserPNetSystem!.User!.FullName.ToLower().Contains(searchLower) ||
                    usp.UserPNetSystem!.User!.UserName.ToLower().Contains(searchLower) ||
                    usp.UserPNetSystem!.User!.Email.ToLower().Contains(searchLower));
            }

            //  Filtrar por tipo de usuario (interno/externo)
            if (isInternal.HasValue)
                query = query.Where(usp => usp.UserPNetSystem!.User!.IsInternal == isInternal.Value);

            // Filtro adicional por estado (UserStateId)
            if (userStateId.HasValue)
            {
                query = query.Where(ups => ups.UserPNetSystem!.User!.UserStatesId == userStateId.Value);
            }

            return query.AsNoTracking();
        }
    }
}