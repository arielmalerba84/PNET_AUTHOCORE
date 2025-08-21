using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Common.Interfaces;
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
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public UserRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

       

        public async Task<IList<User>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(u => u.UserName.Contains(name)).ToListAsync();
        }

        public async Task<PaginatedList<User>> GetByNameFilterAsync(string nameFilter, int pageNumber, int pageSize, bool asTracking = false)
        {
            var query = _dbSet.Where(s => EF.Functions.Like(s.UserName, $"%{nameFilter}%") && !s.IsDeleted);
            // Aplicar tracking según parámetro
            query = asTracking ? query.AsTracking() : query.AsNoTracking();

            // Obtener el total de registros
            var totalCount = await query.CountAsync();

            // Aplicar paginación y ordenamiento
            var items = await query
                .OrderBy(s => s.UserName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<User>(items, totalCount, pageNumber, pageSize);
        }

        //public async Task<IList<User>> GetEnabledAsync(bool IsEnabled)
        //{
        //    return await _dbSet.Where(s => s.IsEnabled).ToListAsync();
        //}

        public async Task<IList<User>> GetExistingAsync(bool isDeleted)
        {
            return await _dbSet.Where(s => !s.IsDeleted).ToListAsync();
        }

        public IQueryable<User> GetUserQuery(bool asTracking = false)
        {
            var a = _contextDB.Users.AsNoTracking().ToList(); // Example usage of AsNoTracking

            var query = _dbSet.OrderBy(x => x.UserName);

            return asTracking ? query.AsTracking() : query.AsNoTracking();
        }

       

       
    }
}
