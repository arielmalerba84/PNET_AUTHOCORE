using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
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
        Task<IList<User>> GetByNameAsync(string name);

       
        //Task<IList<User>> GetEnabledAsync(bool IsEnabled);

        Task<IList<User>> GetExistingAsync(bool isDeleted);

        Task<PaginatedList<User>> GetByNameFilterAsync(string nameFilter, int pageNumber , int pageSize, bool asTracking = false);


    }
}
