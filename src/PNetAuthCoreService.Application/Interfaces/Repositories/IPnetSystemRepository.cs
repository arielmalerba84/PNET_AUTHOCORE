using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IPNetSystemRepository : IBaseRepository<PNetSystem>
    {
        IQueryable<PNetSystem> GetSystemQuery(bool asTracking = false);
        Task<IList<PNetSystem>> GetByNameAsync(string name);

        Task<IList<LookupDto>> GetEnabledAsync(bool IsEnabled);

        Task<IList<PNetSystem>> GetExistingAsync(bool isDeleted);

        Task<PaginatedList<PNetSystem>> GetFilteredList(string Name, int pageNumber , int pageSize, bool asTracking = false);

        Task<bool> ExistsAsync(int id);

        Task<bool> ExistsUpdateNameAsync(int id, string name);
        Task<bool> ExistsUpdateCodeAsync(int id, string code);
        Task<bool> ExistsUpdateApiKeyAsync(int id, string key);
        Task<bool> ExistsNameAsync(string name);
        Task<bool> ExistsCodeAsync(string code);
        Task<bool> ExistsApiKeyAsync(string key);
        IQueryable<PNetSystemsDto> GetAllSystemQuery(string? name, string? code, bool? enabled, bool? deleted);

    }
}
