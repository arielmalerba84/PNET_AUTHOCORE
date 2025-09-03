using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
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
    public class UserPNetSystemRepository : BaseRepository<UserPNetSystemProfile>, IUserPNetSystemRepository
    {

        protected readonly ApplicationDbContext _contextDB;
        public UserPNetSystemRepository(ApplicationDbContext context) : base(context)
        {
            _contextDB = context;
        }



        public async Task<IList<PnetSystem>> GetActiveSystemsByUserIdAsync(int userId)
        {

            // Lista de nombres válidos de perfil
            var validProfiles = new[] { "Admin", "admin","ADMIN" ,"Root","root", "ROOT" };

            // Carga completa con relaciones necesarias
            var systems = await _contextDB.userPNetSystemProfiles
                .Include(usp => usp.UserPnetSystem)
                    .ThenInclude(us => us.PNetSystem)
                .Include(usp => usp.Perfil)
                .Where(usp =>
                    !usp.IsDeleted &&
                    !usp.UserPnetSystem.IsDeleted &&
                    !usp.UserPnetSystem.PNetSystem.IsDeleted &&
                    usp.UserPnetSystem.PNetSystem.IsEnabled &&
                    usp.UserPnetSystem.UserId == userId &&
                    validProfiles.Contains(usp.Perfil.Name)
                )
                .Select(usp => usp.UserPnetSystem.PNetSystem)
                .Distinct()
                .ToListAsync();

            return systems;
        }


       

    }
}
