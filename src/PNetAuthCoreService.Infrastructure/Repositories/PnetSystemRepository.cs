using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class PNetSystemRepository : BaseRepository<PnetSystem>, IPnetSystemRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public PNetSystemRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }
        public IQueryable<PnetSystem> GetSystemQuery(bool asTracking = false)
        {
            var a = _contextDB.Systems.AsNoTracking().ToList(); // Example usage of AsNoTracking

            var query = _dbSet.OrderBy(x => x.Name);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

        public async Task<IList<PnetSystem>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.Name.Contains(name)).ToListAsync();
        }

        public async Task<IList<PnetSystem>> GetEnabledAsync(bool IsEnabled )
        {
            //return await _dbSet.Where(s => s.IsEnabled).ToListAsync();
            return await _dbSet
    .Where(s => s.IsEnabled == IsEnabled)
    .AsNoTracking()  // Recomendado para operaciones de solo lectura
    .ToListAsync();
        }

        public async Task<IList<PnetSystem>> GetExistingAsync(bool isDeleted)
        {
            
            return await _dbSet
       .Where(s => s.IsDeleted == isDeleted)
       .AsNoTracking()  
       .ToListAsync();
        }
    }
}
