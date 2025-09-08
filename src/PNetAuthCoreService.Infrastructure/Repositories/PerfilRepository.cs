using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNet.Framework.Helpers.Utilities;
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
    public class PerfilRepository : BaseRepository<Perfil>, IPerfilRepository
    {
        private readonly ApplicationDbContext _contextDB;

        public PerfilRepository(ApplicationDbContext context) : base(context)
        {
            _contextDB = context;
        }

        public async Task<IList<Perfil>> GetActivosAsync()
        {
            var now = DateTime.UtcNow.ToArgentinaTime();
            return await _dbSet
             .Where(r => !r.IsDeleted
                         && r.DateFrom <= now
                         && (r.DateTo == null || r.DateTo > now))
             .ToListAsync();
        }

        public IQueryable<Perfil> GetAllQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public IQueryable<Perfil> GetAllQueryableByName(string name)
        {
            return _dbSet.Where(x => x.Name.Contains(name));
        }

        // PARA QUE NO GENERE ERROR DE TRACKING LO USO EN EL VALIDADOR UPDATE PARA QUE NO FALLE CUANDO EL HANDLE QUIERA ACTUALIZAR
        public async Task<Perfil?> GetByIdAsNoTrackingAsync(int profileId)
        {
            return await _dbSet
               .AsNoTracking()
               .FirstOrDefaultAsync(x => x.Id == profileId);
                
        }
    }
}
