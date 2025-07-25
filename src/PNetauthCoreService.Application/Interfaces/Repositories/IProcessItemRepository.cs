using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetauthCoreService.Application.Common.Interfaces;
using PNetauthCoreService.Application.authCore.Dto;
using PNetauthCoreService.Domain.Entities;

namespace PNetauthCoreService.Application.Interfaces.Repositories
{
    public interface IProcessItemRepository : IBaseRepository<ProcessItem>
    {
        IQueryable<ProcessItem> GetProcessItemQuery(bool asTracking = false);
        Task<IList<ProcessItem>> GetByNameAsync(string name);
    }
}
