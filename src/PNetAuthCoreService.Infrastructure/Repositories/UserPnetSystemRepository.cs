using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using PNet.Framework.Infrastructure.Repositories;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Users.Dto;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class UserPnetSystemRepository :BaseRepository<UserPnetSystem>, IUserPnetSystemRepository
    {
        protected readonly ApplicationDbContext _contextDB;
    public UserPnetSystemRepository(ApplicationDbContext context) : base(context)
    {

        _contextDB = context;
    }

    //public IQueryable<UserPNetSystemProfile> GetUserStates(string name)
    //{
    //    return _dbSet.Where(x => x..Contains(name));
    //}

        IQueryable<UserPnetSystem> IUserPnetSystemRepository.GetUserStates(int id)
        {
            return _dbSet.Where(s => s.Id == id);
        }
    }
}
