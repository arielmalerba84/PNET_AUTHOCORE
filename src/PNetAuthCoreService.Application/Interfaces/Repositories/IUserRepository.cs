using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        IQueryable<User> GetUserQuery(bool asTracking = false);
        Task<User?> GetByNameAsync(string name);

        Task<User> AddUserWithRelationsAsync(User user);

        Task<User> DeleteUserWithRelationsAsync(int userId);
        Task<bool> ExistsAsync(int userId);

        Task<IList<User>> GetExistingAsync(bool isDeleted);

        Task<bool> ExistsByUserNameAsync(string username);

        Task<PaginatedList<UserDto>> GetByNameFilterAsync(string? nameFilter, int? userstateid, List<int>? perfilid, bool? isInternal, int pageNumber, int pageSize, bool asTracking = false);


        Task<PaginatedList<UserDto>> GetPaginatedUsersAsync(string search, int pageNumber, int pageSize, bool asTracking);

        Task<List<PerfilDto>> GetUserProfilesAsync(int userId, int systemId);
    }
}
