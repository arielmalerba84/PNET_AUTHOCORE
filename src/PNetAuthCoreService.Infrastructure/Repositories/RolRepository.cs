using Microsoft.EntityFrameworkCore;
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
    public class RolRepository : BaseRepository<Rol>, IRolRepository
    {

        protected readonly ApplicationDbContext _contextDB;
        public RolRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }


        public IQueryable<Rol> GetAllQueryableByName(string name)
        {
            return _dbSet.Where(x => x.Name.Contains(name));
        }

        public IQueryable<Rol> GetAllQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<List<Rol>> GetByIdsAsync(List<int> roleIds)
        {
            return await _dbSet
                .Where(r => roleIds.Contains(r.Id) && !r.IsDeleted)
                .ToListAsync();
        }
    }
}
