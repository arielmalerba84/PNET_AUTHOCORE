using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class PNetSystemRepository : BaseRepository<PNetSystem>, IPNetSystemRepository
    {
        protected readonly ApplicationDbContext ContextDB;
        public PNetSystemRepository(ApplicationDbContext context) : base(context)
        {

            ContextDB = context;
        }
        public IQueryable<PNetSystem> GetSystemQuery(bool asTracking = false)
        {
            var a = ContextDB.PNetSystems.AsNoTracking().ToList(); 

            var query = _dbSet.OrderBy(x => x.Name);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

        public IQueryable<PNetSystemsDto> GetAllSystemQuery(string? name, string? code, bool? enabled, bool? deleted)
        {
            var query = _dbSet.AsNoTracking().IgnoreQueryFilters().AsQueryable();

            // Filtros condicionales
            if (!string.IsNullOrWhiteSpace(name))
            {
                var filterName = name.Trim().ToLower();
                query = query.Where(s => s.Name.ToLower().Contains(filterName));
            }

            if (!string.IsNullOrWhiteSpace(code))
            {
                var filterCode = code.Trim().ToLower();
                query = query.Where(s => s.SystemCode.ToLower().Contains(filterCode));
            }

            if (enabled.HasValue)
            {
                query = query.Where(s => s.IsEnabled == enabled.Value);
            }

            if (deleted.HasValue)
            {
                query = query.Where(s => s.IsDeleted == deleted.Value);
            }

            return query
                .OrderBy(s => s.Name)
                .Select(s => new PNetSystemsDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    SystemXApiKey = s.SystemXApiKey,
                    SystemCode = s.SystemCode,
                    CreatedAt = s.CreatedAt,
                    UpdateAt = s.UpdateAt,
                    IsEnabled = s.IsEnabled,
                    RegistrationXApiKey = s.RegistrationXApiKey
                    
                });
        }


        public async Task<IList<PNetSystem>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.Name.Contains(name)).ToListAsync();
        }

        public async Task<IList<LookupDto>> GetEnabledAsync(bool IsEnabled)
        {

            return await _dbSet
                .IgnoreQueryFilters()
                            .Where(s => s.IsEnabled == IsEnabled)
                            .AsNoTracking()  // Recomendado para operaciones de solo lectura
                            .Select(s => new LookupDto
                            {
                                Id = s.Id,
                                Description = s.Name
                            })
                            .ToListAsync();
        }


        public async Task<IList<PNetSystem>> GetExistingAsync(bool isDeleted)
        {
            
            return await _dbSet
                .IgnoreQueryFilters()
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
