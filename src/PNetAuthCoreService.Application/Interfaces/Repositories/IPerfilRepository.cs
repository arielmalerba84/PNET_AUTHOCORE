using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IPerfilRepository : IBaseRepository<Perfil>
    {
        Task<IList<Perfil>> GetActivosAsync();
        IQueryable<Perfil> GetAllQueryableByName(string name);

        Task<Perfil?> GetByIdAsNoTrackingAsync(int profileId);

        IQueryable<Perfil> GetAllQueryable();

    }
}
