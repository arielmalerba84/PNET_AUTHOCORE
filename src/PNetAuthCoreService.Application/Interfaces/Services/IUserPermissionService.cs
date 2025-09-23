using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IUserPermissionService
    {
        Task<List<string>> GetUserPermissionsByEmailAsync(string email, string systemcode);
    }
}
