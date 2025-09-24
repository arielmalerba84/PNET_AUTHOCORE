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
    public class UserPNetSystemProfileRepository : BaseRepository<UserPNetSystemProfile>, IUserPNetSystemProfileRepository
    {
        protected readonly ApplicationDbContext _contextDB;
        public UserPNetSystemProfileRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }

        public async Task<IList<Perfil>> GetActiveProfilesByUserIdAsync(int userId)
        {
            return await _contextDB.UsersPNetSystems
                 .Where(upns => upns.UserId == userId && !upns.IsDeleted)
                 .Join(_contextDB.UsersPNetSystemProfiles,
                     upns => upns.Id,
                     upsProfile => upsProfile.UserPNetSystemId,
                     (upns, upsProfile) => upsProfile)
                 .Where(upsProfile => !upsProfile.IsDeleted)
                 .Join(_contextDB.Perfiles,
                     upsProfile => upsProfile.ProfileId,
                     profile => profile.Id,
                     (upsProfile, profile) => profile)
                 .Where(profile => !profile.IsDeleted &&
                                  (profile.DateTo == null || profile.DateTo > DateTime.UtcNow))
                 .ToListAsync();
        }

    }
}
