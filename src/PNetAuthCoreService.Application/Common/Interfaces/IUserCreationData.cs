using PNetAuthCoreService.Application.Users.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Common.Interfaces
{
    public interface IUserCreationData
    {
        string Email { get; }
        string ProfileCode { get; }
        string SystemCode { get; }
        bool IsInternal { get; }
    }
}
