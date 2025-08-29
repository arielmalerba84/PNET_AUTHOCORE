using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class UserStateRepository : BaseRepository<UserState>, IUserStatesRepository
    {

        protected readonly ApplicationDbContext _contextDB;
        public UserStateRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

        public IQueryable<UserState> GetUserStates(string name)
        {
            return _dbSet.Where(x => x.Name.Contains(name));
        }
    }
}
