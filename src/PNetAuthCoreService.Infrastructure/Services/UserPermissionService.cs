using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IPnetSystemRepository _pnetSystemRepository;

        public UserPermissionService(
            IUserRepository userRepository,
            IUserPNetSystemRepository userPNetSystemRepository,
            IProfileRoleRepository profileRoleRepository,
            IPnetSystemRepository pnetSystemRepository  )
        {
            _userRepository = userRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
            _profileRoleRepository = profileRoleRepository;
            _pnetSystemRepository = pnetSystemRepository;
        }

        public async Task<List<string>> GetUserPermissionsByEmailAsync(string email, string systemcode)
        {
            var user = await _userRepository.GetOneAsync( u => u.Email == email);
            

            var system = await _pnetSystemRepository.GetOneAsync(s => s.SystemCode == systemcode);
            

            var codigoroles = await _userPNetSystemRepository.GetUserRoleCodesAsync(user!.Id,system!.Id);

            return codigoroles ;
        }
    }
}
