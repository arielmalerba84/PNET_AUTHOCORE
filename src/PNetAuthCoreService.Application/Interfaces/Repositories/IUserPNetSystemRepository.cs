using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IUserPNetSystemRepository : IBaseRepository<UserPNetSystem>
    {
        Task<IList<PNetSystem>> GetActiveSystemsByUserIdAsync(int userId);

        Task<IList<Perfil>> GetActiveProfilesByUserIdAsync(int userId, int pnetSystemId);

        Task<List<Perfil>> GetAvailableProfilesForUserAsync(int userId, int systemId);

        Task<IList<string>> GetProfileNameByUserIdAsync(int userId, int pnetSystemId);
        Task<List<string>> GetUserRoleCodesAsync(int userId, int sistemId);

        IQueryable<UserPNetSystem> GetAllQueryable();
        Task<UserPNetSystem> AddUserSystemWithProfilesAsync(int userId, int pnetSystemId, List<int> profileIds);
        IQueryable<UserPNetSystemProfile> GetUsersFilteredQueryable(int? userId,int? pnetSystemId, int? profileId, string? search, bool? isInternal, int? userStateId);
    }
}
