using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IPnetSystemRepository : IBaseRepository<PnetSystem>
    {
        IQueryable<PnetSystem> GetSystemQuery(bool asTracking = false);
        Task<IList<PnetSystem>> GetByNameAsync(string name);

        Task<IList<PnetSystem>> GetEnabledAsync(bool IsEnabled);

        Task<IList<PnetSystem>> GetExistingAsync(bool isDeleted);

    }
}
