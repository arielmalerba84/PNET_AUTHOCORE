using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IJwtService
    {
        public string GenerateJwtToken(LoginSecmanResponseDto loginSecmanResponseDto, List<string> permissions, User user, IList<string> perfiles);

        public ResultResponse<bool> ValidateToken(string token);

        public ResultResponse<bool> Logout(string token);
    }
}
