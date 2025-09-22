using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IProfileRoleRepository : IBaseRepository<PerfilRol>
    {
        Task<IList<PerfilRol>> GetRolesbyProfileIdAsync(int profileId);
        Task<IList<LookupDto>> GetAvailableRolesbyProfileIdAsync(int systemId, int profileId);
        Task <IList<PerfilRol>> AddManyAsync(IEnumerable<PerfilRol> perfilRoles);
        Task<bool> ExistsAsync(int ProfileId, int RolId);
        Task<PerfilRol?> GetOneIncludingDeletedAsync(Expression<Func<PerfilRol, bool>> predicate);
        IQueryable<PerfilRol> GetAllQueryable();


    }
}
