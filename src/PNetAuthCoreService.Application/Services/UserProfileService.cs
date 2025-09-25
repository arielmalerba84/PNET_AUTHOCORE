using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Services
{
    public class UserProfileService : IUserProfileService
    {
        public Task<User> UpdateExternalUserProfilesAsync(User user, int pnetSystemId, List<int> profiles, DateTime? dateFrom, DateTime? dateTo, bool isEnabled, string? email)
        {
            throw new NotImplementedException();
        }

        public Task<User> UpdateInternalUserProfilesAsync(User user, int pnetSystemId, List<int> profiles, DateTime? dateFrom, DateTime? dateTo, bool isEnabled)
        {
            throw new NotImplementedException();
        }
    }
}
