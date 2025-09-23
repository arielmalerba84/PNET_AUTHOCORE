using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    
        public interface IUserProfileService
        {
            Task<User> UpdateInternalUserProfilesAsync(User user, int pnetSystemId, List<int> profiles, DateTime? dateFrom, DateTime? dateTo, bool isEnabled);
            Task<User> UpdateExternalUserProfilesAsync(User user, int pnetSystemId, List<int> profiles, DateTime? dateFrom, DateTime? dateTo, bool isEnabled, string? email);
        }

    }
