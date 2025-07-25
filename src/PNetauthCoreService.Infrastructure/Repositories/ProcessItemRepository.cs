using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetauthCoreService.Application.Interfaces.Repositories;
using PNetauthCoreService.Application.authCore.Dto;
using PNetauthCoreService.Domain.Entities;
using PNetauthCoreService.Infrastructure.Data;

namespace PNetauthCoreService.Infrastructure.Repositories
{
    public class ProcessItemRepository :  BaseRepository<ProcessItem>, IProcessItemRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public ProcessItemRepository(ApplicationDbContext context) : base(context) {

            _contextDB = context;
        }

        public IQueryable<ProcessItem> GetProcessItemQuery(bool asTracking = false)
        {
            var a = _contextDB.ProcessItems.AsNoTracking().ToList(); // Example usage of AsNoTracking

            var query = _dbSet.OrderBy(x => x.ProcessDescription);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

        public async Task<IList<ProcessItem>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.ProcessDescription.Contains(name)).ToListAsync();
        }
    }

}
