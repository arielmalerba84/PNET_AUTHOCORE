using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Repositories
{
    public interface IUserPnetSystemProfileRepository : IBaseRepository<UserPNetSystemProfile>
    {
        IQueryable<UserPNetSystemProfile> GetUserStates(int id);
    }
}
