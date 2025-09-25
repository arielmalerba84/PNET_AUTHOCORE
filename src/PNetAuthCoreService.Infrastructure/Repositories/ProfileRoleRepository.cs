using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNet.Framework.Helpers.Utilities;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class ProfileRoleRepository : BaseRepository<PerfilRol>, IProfileRoleRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public ProfileRoleRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

        public async Task<IList<PerfilRol>> AddManyAsync(IEnumerable<PerfilRol> perfilRoles)
        {
            await _contextDB.AddRangeAsync(perfilRoles);
            await _contextDB.SaveChangesAsync();

            return perfilRoles.ToList();
        }


        public async Task<bool> ExistsAsync(int ProfileId, int RolId)
        {
          return await _contextDB.PerfilRoles.AnyAsync( pr => pr.ProfileId == ProfileId 
                                                       && pr.RoleId == RolId && 
                                                       !pr.IsDeleted); // solo activos
        }

        public async Task<IList<LookupDto>> GetAvailableRolesbyProfileIdAsync(int systemId, int profileId)
        {
            //Roles asignados al perfil
           var assignedRolesId = await _contextDB.PerfilRoles
                .Where( pr => pr.ProfileId == profileId && !pr.IsDeleted )
                .Select( pr => pr.RoleId)
                .ToListAsync();

            //roles no asignados al perfil  

            var argentinaNow = DateTime.UtcNow.ToArgentinaTime();

            var avaiableRoles = await _contextDB.Roles
                .Where(r => r.PNetSystemId == systemId &&
                            !r.IsDeleted &&
                            (r.DateTo == null || r.DateTo > argentinaNow) &&
                            !assignedRolesId.Contains(r.Id))
                .Select(x => new LookupDto() { 
                    Id = x.Id,
                    Description = x.Name
                })
                .ToListAsync();

            return avaiableRoles;
               
           
        }

        public async Task<PerfilRol?> GetOneIncludingDeletedAsync(Expression<Func<PerfilRol, bool>> predicate)
          => await _dbSet
                    .IgnoreQueryFilters() // ignora el global filter de borrado lógico
                    .FirstOrDefaultAsync(predicate);


        public async Task<IList<PerfilRol>> GetRolesbyProfileIdAsync(int profileId)
        {
            return await  _dbSet
                .Include(pr => pr.Rol).Include(pr => pr.Perfil)
                .Where(pr => pr.ProfileId == profileId && !pr.IsDeleted)
                .ToListAsync();    
        }

        public IQueryable<PerfilRol> GetAllQueryable()
        {
            return _dbSet.AsQueryable();
        }
    }
}
