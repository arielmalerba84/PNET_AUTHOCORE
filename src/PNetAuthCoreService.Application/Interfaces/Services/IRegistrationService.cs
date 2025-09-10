using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IRegistrationService
    {
            Task<ResultResponse<CreateUserResponseDto>> CreateExternalInAuthCore(CreateExternalUserCommand command, bool isInternal, CancellationToken cancellationToken);

        Task<ResultResponse<CreateUserResponseDto>> CreateInternalInAuthCore(
            CreateInternalUserCommand command, bool isInternal, CancellationToken cancellationToken);
    }
}
