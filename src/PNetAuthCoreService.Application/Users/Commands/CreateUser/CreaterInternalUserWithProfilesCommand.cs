using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateInternalUserWithProfilesCommand : IRequest<ResultResponse<CreateInternalUserResponseDto>>
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsInternal { get; set; } = true;
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int PNetSystemId { get; set; }
        public List<int> Profiles { get; set; } = new List<int>();
    }

    public class CreateInternalUserWithProfilesCommandHandler : IRequestHandler<CreateInternalUserWithProfilesCommand, ResultResponse<CreateInternalUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IPNetSystemRepository _pnetSystemRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;

        public CreateInternalUserWithProfilesCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ISecmanApiClient secmanApiClient,
            IPNetSystemRepository pnetSystemRepository,
            IUserPNetSystemRepository userPNetSystemRepository,
            IDateTimeHelper dateTimeHelper)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _pnetSystemRepository = pnetSystemRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
            _dateTimeHelper = dateTimeHelper;
        }

        public async Task<ResultResponse<CreateInternalUserResponseDto>> Handle(CreateInternalUserWithProfilesCommand command, CancellationToken cancellationToken)
        {
            var userSecman = await MapToUserSecman(command);
            var secmanResponse = await _secmanApiClient.CreateUser(userSecman);

            // Solo continuamos si Secman dice Success
            if (secmanResponse.Success)
            {
                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    var existingUser = await _userRepository.GetByNameAsync(command.Email);

                    //  Caso 1: Usuario NO existe → se crea completo con relaciones
                    if (existingUser is null)
                    {
                        var newUser = MapToUser(command);
                        var userAdded = await _userRepository.AddUserWithRelationsAsync(newUser);
                        await _unitOfWork.CommitAsync();

                        var response = MapToResponse(userAdded, command.PNetSystemId);
                        return ResultResponse<CreateInternalUserResponseDto>.Ok(response);
                    }

                    // Caso 2: Usuario EXISTE → verificamos si ya tiene el sistema vinculado
                    var alreadyLinked = existingUser.UserPNetSystems!
                        .Any(ups => ups.PNetSystemId == command.PNetSystemId);

                    if (!alreadyLinked)
                    {
                        await _userPNetSystemRepository.AddUserSystemWithProfilesAsync(
                            existingUser.Id,
                            command.PNetSystemId,
                            command.Profiles
                        );
                        await _unitOfWork.CommitAsync();
                    }

                    var updatedUser = await _userRepository.GetByNameAsync(command.Email);
                    var responseUpdated = MapToResponse(updatedUser!, command.PNetSystemId);
                    return ResultResponse<CreateInternalUserResponseDto>.Ok(responseUpdated);
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackAsync();
                    throw new CommandException("Error al guardar datos", ex);
                }
            }

            // Si Secman falla → devolvemos error
            var errorDetail = string.Join(" | ", secmanResponse.Errors.Select(e => e.Description));
            throw new RestApiException($"Error en registración: {errorDetail}");
        }

        private async Task<CreateUserSecmanCommand> MapToUserSecman(CreateInternalUserWithProfilesCommand request)
        {
            var generatePassword = await _secmanApiClient.GeneratePasswordAsync();
            var system = await _pnetSystemRepository.GetByIdAsync(request.PNetSystemId);

            return new CreateUserSecmanCommand
            {
                email = request.Email,
                fullname = request.FullName,
                password = generatePassword.Data.Password,
                SystemXApiKey = system!.SystemXApiKey.Trim(),
                status_id = 2,
                organization_id = 1,
                comment = "",
                sendPasswordByEmail = 0,
                is_internal = request.IsInternal,
                roles = new System.Collections.Generic.List<SecmanRol>
                {
                    new SecmanRol { Id = 93, Name = "admin", IsDefault = false },
                    new SecmanRol { Id = 94, Name = "user", IsDefault = false }
                }
            };
        }

        private User MapToUser(CreateInternalUserWithProfilesCommand request)
        {
            return new User
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                CreatedAt = DateTime.Now.ToArgentinaTime(),
                UserStatesId = 2,
                IsInternal = request.IsInternal,
                IsDeleted = false,
                IsRoot = false,
                UserPNetSystems = new[]
                {
                    new UserPNetSystem
                    {
                        PNetSystemId = request.PNetSystemId,
                        CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                        IsDeleted = false,
                        UserPNetSystemProfiles = request.Profiles
                            .Select(profileId => new UserPNetSystemProfile
                            {
                                ProfileId = profileId,
                                DateFrom = _dateTimeHelper.ToDateOnly(request.DateFrom),
                                DateTo = _dateTimeHelper.ToDateOnly(request.DateTo),
                                AssignmentDate = DateTime.UtcNow.ToArgentinaTime(),
                                IsDeleted = false
                            }).ToList()
                    }
                }.ToList()
            };
        }

        private CreateInternalUserResponseDto MapToResponse(User user, int pNetSystemId)
        {
            var currentSystem = user.UserPNetSystems?.FirstOrDefault(ups => ups.PNetSystemId == pNetSystemId);

            return new CreateInternalUserResponseDto
            {
                Email = user.Email,
                UserStateId = user.UserStatesId,
                IsDeleted = user.IsDeleted,
                IsInternal = user.IsInternal,
                PNetSystemId = currentSystem?.PNetSystemId ?? 0,
                Profiles = currentSystem?.UserPNetSystemProfiles?
                                .Select(usp => usp.Perfil?.Name ?? string.Empty)
                                .ToList()
                            ?? new List<string>()
            };
        }

    }
}
