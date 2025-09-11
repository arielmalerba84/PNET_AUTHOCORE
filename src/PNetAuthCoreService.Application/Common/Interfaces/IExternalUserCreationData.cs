using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Common.Interfaces
{
    public interface IExternalUserCreationData : IUserCreationData
    {

        string Name { get; }
        string LastName { get; }
    }
}
