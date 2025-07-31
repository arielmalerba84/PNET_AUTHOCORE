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
    public class RolRepository :  BaseRepository<Rol>, IRolRepository
    {
    
        protected readonly ApplicationDbContext _contextDB;
        public RolRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

       /* public async Task<List<Rol>> GetByNameAsync(string name)
        {
            return await _dbSet.Where(x => x.Name.Contains(name)).ToListAsync();
        }*/

        public IQueryable<Rol> GetAllQueryableByName(string name)
        {
            return _dbSet.Where(x => x.Name.Contains(name));
        }
    }
}
