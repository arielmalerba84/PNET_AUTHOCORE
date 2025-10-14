using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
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
    public class CreateExternalUserWithRelationsCommand : IRequest<ResultResponse<CreateUserExternalResponseDto>>
    {
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsInternal { get; set; } = false;
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int PNetSystemId { get; set; }
        public List<int> Profiles { get; set; } = new List<int>();
    }

    public class CreateUserExternalWithRelationsCommandHandler : IRequestHandler<CreateExternalUserWithRelationsCommand, ResultResponse<CreateUserExternalResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPNetSystemRepository _pnetSystemRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ILogger<CreateUserExternalWithRelationsCommandHandler> _logger;
        private readonly IConfiguration _configuration;

        public CreateUserExternalWithRelationsCommandHandler(
            IUserRepository userRepository,
            IPNetSystemRepository pnetSystemRepository,
            IUserPNetSystemRepository userPNetSystemRepository,
            IUnitOfWork unitOfWork,
            ISecmanApiClient secmanApiClient,
            IDateTimeHelper dateTimeHelper,
            ILogger<CreateUserExternalWithRelationsCommandHandler> logger,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _pnetSystemRepository = pnetSystemRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _dateTimeHelper = dateTimeHelper;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<ResultResponse<CreateUserExternalResponseDto>> Handle(CreateExternalUserWithRelationsCommand command, CancellationToken cancellationToken)
        {
            var userSecman = await MapToUserSecman(command);
            _logger.LogInformation("Llamando a Secman con SystemId {SystemId} y ApiKey {ApiKey}", command.PNetSystemId, userSecman.SystemXApiKey);

            var secmanResponse = await _secmanApiClient.CreateUser(userSecman);

            if (secmanResponse.Success)
            {
                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    var existingUser = await _userRepository.GetByNameAsync(command.UserName);

                    //  Caso 1: Usuario NO existe → se crea completo con relaciones
                    if (existingUser is null)
                    {
                        var newUser = MapToUser(command);
                        var userAdded = await _userRepository.AddUserWithRelationsAsync(newUser);
                        await _unitOfWork.CommitAsync();

                        var response = MapToResponse(userAdded, userSecman.password, command.PNetSystemId);
                        return ResultResponse<CreateUserExternalResponseDto>.Ok(response);
                    }

                    // Caso 2: Usuario EXISTE → verificamos si ya tiene el sistema vinculado
                    var alreadyLinked = existingUser.UserPNetSystems!
                        .Any(ups => ups.PNetSystemId == command.PNetSystemId);

                    if (!alreadyLinked)
                    {
                        // Solo agregamos el nuevo sistema y sus perfiles
                        await _userPNetSystemRepository.AddUserSystemWithProfilesAsync(
                            existingUser.Id,
                            command.PNetSystemId,
                            command.Profiles
                        );

                        await _unitOfWork.CommitAsync();
                    }

                    // Consultamos nuevamente para devolver los datos actualizados
                    var userUpdated = await _userRepository.GetByNameAsync(command.UserName);
                    var responseExisting = MapToResponse(userUpdated!, userSecman.password, command.PNetSystemId);

                    return ResultResponse<CreateUserExternalResponseDto>.Ok(responseExisting);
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

        private async Task<CreateUserSecmanCommand> MapToUserSecman(CreateExternalUserWithRelationsCommand request)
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
                is_internal = request.IsInternal
            };
        }

        private User MapToUser(CreateExternalUserWithRelationsCommand request)
        {
            return new User
            {
                UserName = request.UserName,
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

        private CreateUserExternalResponseDto MapToResponse(User user, string password, int pNetSystemId)
        {
            var currentSystem = user.UserPNetSystems!
                .FirstOrDefault(ups => ups.PNetSystemId == pNetSystemId);

            return new CreateUserExternalResponseDto
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                UserStateId = user.UserStatesId,
                IsDeleted = user.IsDeleted,
                IsInternal = user.IsInternal,
                Password = password,
                PNetSystemId = currentSystem?.PNetSystemId ?? 0,
                Profiles = currentSystem?.UserPNetSystemProfiles?
                    .Select(usp => usp.Perfil!.Name)
                    .ToList() ?? new List<string>()
            };
        }
    }
}
