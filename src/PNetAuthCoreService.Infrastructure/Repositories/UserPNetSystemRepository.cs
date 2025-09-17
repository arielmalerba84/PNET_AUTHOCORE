using Microsoft.EntityFrameworkCore;
using PNet.Framework.Helpers.Utilities;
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



      
           public async Task<IList<PNetSystem>> GetActiveSystemsByUserIdAsync(int userId)
        {
            //Solucion parcial harcodeada hasta que este esten los nombres validos confirmados
          
            var validProfiles = new[] { "Admin", "Root", "Perfil Admin", "Root" };


            // Obtener los perfiles activos del usuario
            var systems = await _contextDB.UsersPNetSystemProfiles
                .Include(usp => usp.UserPnetSystem)      
                    .ThenInclude(us => us!.PNetSystem)   
                .Include(usp => usp.Perfil)              
                .Where(usp =>
                    !usp.IsDeleted &&
                    usp.UserPnetSystem != null &&
                    !usp.UserPnetSystem.IsDeleted &&
                    usp.UserPnetSystem.PNetSystem != null &&
                    !usp.UserPnetSystem.PNetSystem.IsDeleted &&
                    usp.UserPnetSystem.PNetSystem.IsEnabled &&
                    usp.UserPnetSystem.UserId == userId &&
                    usp.Perfil != null &&
                    validProfiles.Contains(usp.Perfil.Name)
                )
                .Select(usp => usp.UserPnetSystem!.PNetSystem!)
                .ToListAsync();

            return systems;

        }

        public async Task<List<string>> GetUserRoleCodesAsync(int userId, int PntSystemId)
        {
            // Traés la hora actual en Argentina
            var nowArgentina = DateTime.UtcNow.ToArgentinaTime();

            var rolesCodes = await _contextDB.UsersPNetSystemProfiles
                .Where(usp => !usp.IsDeleted &&
                              usp.UserPnetSystem!.UserId == userId &&
                              usp.UserPnetSystem!.PNetSystemId == PntSystemId &&
                              !usp.Perfil!.IsDeleted &&
                              (usp.DateTo == null || usp.DateTo > nowArgentina))
                .SelectMany(usp => usp.Perfil!.PerfilRoles!)
                .Where(pr => !pr.IsDeleted)
                .Select(pr => pr.Rol!.Code)
                .ToListAsync();

            return rolesCodes;

        }
    }

}






