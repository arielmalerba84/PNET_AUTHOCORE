using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IPnetSystemRepository : IBaseRepository<PnetSystem>
    {
        IQueryable<PnetSystem> GetSystemQuery(bool asTracking = false);
        Task<IList<PnetSystem>> GetByNameAsync(string name);

        Task<IList<PnetSystem>> GetEnabledAsync(bool IsEnabled);

        Task<IList<PnetSystem>> GetExistingAsync(bool isDeleted);

        Task<PaginatedList<PnetSystem>> GetFilteredList(string Name, int pageNumber , int pageSize, bool asTracking = false);

        Task<bool> ExistsAsync(int id);

    }
}
