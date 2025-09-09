using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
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
    public class UserPnetSystemProfileRepository : BaseRepository<UserPNetSystemProfile>, IUserPnetSystemProfileRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public UserPnetSystemProfileRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

        public IQueryable<UserPNetSystemProfile> GetUserStates(int id)
        {
           

            return  _dbSet.Where(s => s.Id == id );
        }

    }
}
