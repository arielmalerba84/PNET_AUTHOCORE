using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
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

        public async Task<IList<PerfilRol>> GetRolesbyProfileIdAsync(int profileId)
        {
            return await  _dbSet
                .Include(pr => pr.Rol).Include(pr => pr.Perfil)
                .Where(pr => pr.ProfileId == profileId && !pr.IsDeleted)
                .ToListAsync();    
        }
    }
}
