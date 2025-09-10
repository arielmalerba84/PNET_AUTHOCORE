using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IRegistrationHelperService
    {
        public Task CreateUserPnetSystemProfile(User user, CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser);

        PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand CreateSecmanExtUserCommand(
        CreateExternalUserCommand command, bool Isinternal, CancellationToken cancellationToken);

        PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand CreateSecmanIntUserCommand(
        CreateInternalUserCommand command, bool Isinternal, CancellationToken cancellationToken);

        User UserCreate(CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser, bool IsInternal);

    }
}
