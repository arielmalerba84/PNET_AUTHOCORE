
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IUserPNetSystemRepository :IBaseRepository<UserPNetSystemProfile>
    {
        Task<IList<PNetSystem>> GetActiveSystemsByUserIdAsync(int userId);
        Task<List<string>> GetUserRoleCodesAsync(int userId, int sistemId);

        IQueryable<UserPNetSystem> GetAllQueryable();
    }
}
