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
    public class PNetSystemRepository : BaseRepository<PNetSystem>, IPNetSystemRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public PNetSystemRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }
        public IQueryable<PNetSystem> GetSystemQuery(bool asTracking = false)
        {
            var a = _contextDB.PNetSystems.AsNoTracking().ToList(); 

            var query = _dbSet.OrderBy(x => x.Name);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

        public async Task<IList<PNetSystem>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.Name.Contains(name)).ToListAsync();
        }

        public async Task<IList<PNetSystem>> GetEnabledAsync(bool IsEnabled )
        {

            return await _dbSet
                            .Where(s => s.IsEnabled == IsEnabled)
                            .AsNoTracking()  // Recomendado para operaciones de solo lectura
                            .ToListAsync();
        }

        public async Task<IList<PNetSystem>> GetExistingAsync(bool isDeleted)
        {
            
            return await _dbSet
                       .Where(s => s.IsDeleted == isDeleted)
                       .AsNoTracking()  
                       .ToListAsync();
        }

        public async Task<PaginatedList<PNetSystem>> GetFilteredList(string Name, int pageNumber, int pageSize, bool asTracking = false)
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

            return new PaginatedList<PNetSystem>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _dbSet.AnyAsync(s => s.Id == id && !s.IsDeleted);
        }


        public async Task<bool> ExistsNameAsync(string name)
        {
            return await _dbSet.AnyAsync(
               s => !s.IsDeleted && s.Name.ToUpper() == name.ToUpper()
           );
        }

        public async Task<bool> ExistsCodeAsync(string code)
        {
            return await _dbSet.AnyAsync(
              s => !s.IsDeleted && s.SystemCode.ToUpper() == code.ToUpper()
          );
        }

        public async Task<bool> ExistsApiKeyAsync(string key)
        {
            return await _dbSet.AnyAsync(
             s => !s.IsDeleted && s.SystemXApiKey.ToUpper() == key.ToUpper()
         );
        }

        public async Task<bool> ExistsUpdateNameAsync(int id, string name)
        {
            return await _dbSet.AnyAsync(
                s => s.Id != id && !s.IsDeleted && s.Name.ToUpper() == name.ToUpper()
            );
        }

        public async Task<bool> ExistsUpdateCodeAsync(int id, string code)
        {
            return await _dbSet.AnyAsync(
                            s => s.Id != id && !s.IsDeleted && s.SystemCode.ToUpper() == code.ToUpper()
                        );
        }

        public async Task<bool> ExistsUpdateApiKeyAsync(int id, string key)
        {
            return await _dbSet.AnyAsync(
                            s => s.Id != id && !s.IsDeleted && s.SystemXApiKey.ToUpper() == key.ToUpper()
                        );
        }

 
    }
}
