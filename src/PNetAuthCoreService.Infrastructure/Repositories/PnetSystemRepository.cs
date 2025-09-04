using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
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
            var a = _contextDB.UsersPNetSystems.AsNoTracking().ToList(); 

            var query = _dbSet.OrderBy(x => x.Name);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

        public async Task<IList<PnetSystem>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.Name.Contains(name)).ToListAsync();
        }

        public async Task<IList<PnetSystem>> GetEnabledAsync(bool IsEnabled )
        {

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

        public async Task<PaginatedList<PnetSystem>> GetFilteredList(string Name, int pageNumber, int pageSize, bool asTracking = false)
        {
            var query = _dbSet.Where(s => EF.Functions.Like(s.Name, $"%{Name}%") && !s.IsDeleted);
            // Aplicar tracking según parámetro
            query = asTracking ? query.AsTracking() : query.AsNoTracking();

            // Obtener el total de registros
            var totalCount = await query.CountAsync();

            // Aplicar paginación y ordenamiento
            var items = await query
                .OrderBy(s => s.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<PnetSystem>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _dbSet.AnyAsync(s => s.Id == id && !s.IsDeleted);
        }
    }
}
