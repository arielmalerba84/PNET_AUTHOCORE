using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IRolRepository : IBaseRepository<Rol>
    {
        //Task<IList<Rol>> GetActivosAsync();
        IQueryable<Rol> GetAllQueryableByName(string name);
        IQueryable<Rol> GetAllQueryable();

        Task<List<Rol>> GetByIdsAsync(List<int> roleIds);

        IQueryable<RolDto> GetAllRolQuery(string? name, DateTime? dateFrom, DateTime? dateTo,int? systemId);
        Task<IList<LookupDto>> GetAllWithSelectAsync(int? PNetSystemId, int? RoleId);

    }

}
