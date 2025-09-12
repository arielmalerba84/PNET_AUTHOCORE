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
    public class UserPNetSystemRepository :BaseRepository<UserPNetSystem>, IUserPNetSystemRepository
    {
        protected readonly ApplicationDbContext _contextDB;
    public UserPNetSystemRepository(ApplicationDbContext context) : base(context)
    {

        _contextDB = context;
    }

        public async Task<IList<PNetSystem>> GetActiveSystemsByUserIdAsync(int userId)
        {
            return await _contextDB.UserPNetSystems
                .Where(upns => upns.UserId == userId && !upns.IsDeleted)
                 .Join(_contextDB.PNetSystems,
                     upns => upns.PNetSystemId,
                     ps => ps.Id,
                     (upns, ps) => ps)
                 .Where(ps => ps.IsEnabled && !ps.IsDeleted)
                 .ToListAsync();
        }

       

    }
}
