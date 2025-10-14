using PNetAuthCoreService.Application.Common.Interfaces;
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
    public interface IRegistrationHelperService
    {
     //   public Task CreateUserPnetSystemProfile(User user, CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser);

        PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserSecmanCommand CreateSecmanExtUserCommand(
        CreateExternalUserCommand command, CancellationToken cancellationToken);

        PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserSecmanCommand CreateSecmanIntUserCommand(
        CreateInternalUserCommand command,CancellationToken cancellationToken);

     //   User UserCreate(CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser, bool IsInternal);

        Task<SecmanUserVerificationResult> VerifySecmanUserAsync(string email, string apikey);

        User UserCreate(IUserCreationData userData);
        Task CreateUserPNetSystemProfile(User user, IUserCreationData userData);

        User UserCreateFromExternal(CreateExternalUserCommand command);
        User UserCreateFromInternal(CreateInternalUserCommand command);

        Task CreateUserPNetSystemProfileFromExternal(User user, CreateExternalUserCommand command);
        Task CreateUserPNetSystemProfileFromInternal(User user, CreateInternalUserCommand command);

    }
}
