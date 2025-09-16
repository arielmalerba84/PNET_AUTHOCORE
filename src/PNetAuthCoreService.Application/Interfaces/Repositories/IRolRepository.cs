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
        //Task<List<Rol>> GetByNameAsync(string name);
        IQueryable<Rol> GetAllQueryableByName(string name);
        IQueryable<Rol> GetAllQueryable();

        Task<List<Rol>> GetByIdsAsync(List<int> roleIds);

        IQueryable<RolDto> GetAllSystemQuery(string? name, DateTime? dateFrom, DateTime? dateTo);

    }

}
