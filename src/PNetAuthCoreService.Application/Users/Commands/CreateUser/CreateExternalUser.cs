
using MediatR;
using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Error = PNet.Framework.Aplication.Common.Wrappers.Error;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateExternalUserCommand : IRequest<ResultResponse<CreateUserResponseDto>>//
    {

        public ExternalUserDto Request { get; }

        public CreateExternalUserCommand(ExternalUserDto request)
        {
            Request = request;

        }


    }

    public class CreateExternalUserCommandHandler : IRequestHandler<CreateExternalUserCommand, ResultResponse<CreateUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPnetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPnetSystemRepository _userPnetSystemRepository;
        private readonly IUserPnetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<CreateExternalUserCommandHandler> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public CreateExternalUserCommandHandler(
           IUserRepository userRepository,
           IUnitOfWork unitOfWork,
           ISecmanApiClient secmanApiClient,
           ILogger<CreateExternalUserCommandHandler> logger,
           IPnetSystemRepository netSystemRepository,
           IPerfilRepository perfilRepository,
           IUserPnetSystemRepository userPnetSystemRepository,
           IUserPnetSystemProfileRepository userPNetSystemProfileRepository)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;
            _netSystemRepository = netSystemRepository;
            _perfilRepository = perfilRepository;
            _userPnetSystemRepository = userPnetSystemRepository;
            _userPNetSystemProfileRepository = userPNetSystemProfileRepository;
        }

        public async Task<ResultResponse<CreateUserResponseDto>> Handle(CreateExternalUserCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _logger.LogInformation("Iniciando proceso de alta de usuario externo: {Email}", request.Request.Email);

                var username = request.Request.Email.Split('@')[0];


                // 1. Verificar si el usuario ya existe en AuthCore
                var existingUserEmail = await _userRepository.GetOneAsync(r => r.Email.ToLower() == request.Request.Email.ToLower());
                if (existingUserEmail != null)
                {
                    _logger.LogWarning("El usuario {Email} ya existe en AuthCore", request.Request.Email);
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "El email ya se encuentra registrado en el sistema"));
                }

                var existingUserName = await _userRepository.GetOneAsync(r => r.UserName.ToLower() == username.ToLower());
                if (existingUserName != null)
                {
                    _logger.LogWarning("El username {username} ya existe en AuthCore", username);
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "El username ya se encuentra registrado en el sistema"));
                }


                var existingSystem = await _netSystemRepository.GetOneAsync(s => s.SystemCode.ToLower() == request.Request.SystemCode.ToLower());
                if (existingSystem == null)
                {
                    _logger.LogWarning("El sistema {SystemCode} no existe en AuthCore", request.Request.SystemCode);
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "Verifiqe codigo de sistema"));
                }

                var existingProfile = await _perfilRepository.GetOneAsync(s => s.ProfileCode.ToLower() == request.Request.ProfileCode.ToLower());
                if (existingProfile == null)
                {
                    _logger.LogWarning("El perfil {ProfileCode} no existe en AuthCore", request.Request.ProfileCode);
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "Verifiqe codigo de perfil"));
                }



                // 2. Verificar en Secman
                var secmanUsers = await _secmanApiClient.GetSecmanUsers();

                if (!secmanUsers.Success)
                {
                    _logger.LogError("Error al obtener usuarios de Secman: {Message}", "error");
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "Error al comunicarse con Secman"));
                }

                var secmanUser = secmanUsers.Data?.FirstOrDefault(u =>
                    u.Email.Equals(request.Request.Email, StringComparison.OrdinalIgnoreCase));

                // 3. Manejar los diferentes casos según la existencia en Secman
                if (secmanUser != null)
                {
                    // Caso 1: Usuario existe en Secman con estado distinto de 2/3
                    if (secmanUser.Status != "2" && secmanUser.Status != "3")
                    {
                        _logger.LogWarning("Usuario {Email} existe en Secman con estado inválido: {Status}",
                           request.Request.Email, secmanUser.Status);
                        return ResultResponse<CreateUserResponseDto>.Failure(
                            new Error(ErrorCodeResponse.FieldDataInvalid,
                            $"No se pudo completar el alta del usuario. Estado en Secman: {secmanUser.Status}"));
                    }

                    // Caso 2: Usuario existe en Secman con estado 2 (activo)
                    if (secmanUser.Status == "2")
                    {
                        var result = await CreateUserInAuthCore(request, existingSystem, existingProfile, false, cancellationToken);
                        await _unitOfWork.CommitAsync();
                        return result;
                    }
                }

                // Caso 3: Usuario no existe en Secman - crear en ambos sistemas
                var createResult = await CreateUserInBothSystems(request, existingSystem, existingProfile, cancellationToken);
                await _unitOfWork.CommitAsync();
                return createResult;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "Error inesperado al crear usuario interno: {Email}", request.Request.Email);
                return ResultResponse<CreateUserResponseDto>.Failure(
                    new Error(ErrorCodeResponse.Exception,
                    "No se pudo realizar el alta del usuario " + ex.Message));
            }
        }

        private async Task<ResultResponse<CreateUserResponseDto>> CreateUserInBothSystems(
          CreateExternalUserCommand command, PnetSystem system, Perfil profile, CancellationToken cancellationToken)
        {
            
            
            var secmanCommand = new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand
            {
                email = command.Request.Email,
                fullname = string.Concat(command.Request.Name, " ", command.Request.LastName),
                password = _secmanApiClient.GeneratePasswordAsync().Result.Data.Password,
                status_id = 2, // Activo
                organization_id = 1, // ProvincialNET (valor por defecto)
                comment = "Usuario externo creado automáticamente",
                send_password_by_email = 0, // No enviar por email
                is_internal = false,
                roles = _secmanApiClient.GetSecmanRoles().Result.Data.Roles
                //new List<PNetAuthCoreService.Application.Role.Dto.RolDto>
                //{
                //    new PNetAuthCoreService.Application.Role.Dto.RolDto
                //    {
                //        Id = 1,
                //        Name = "Usuario",
                //        IsDefault = true
                //    }
                //}
            };

            var secmanResult = await _secmanApiClient.CreateUser(secmanCommand);

            if (!secmanResult.Success)
            {
                _logger.LogError("Error al crear usuario en Secman: {Message}", "error");
                return ResultResponse<CreateUserResponseDto>.Failure(
                    new Error(ErrorCodeResponse.FieldDataInvalid, "Error al crear usuario en Secman"));
            }

           
            return await CreateUserInAuthCore(command, system, profile, false, cancellationToken);
        }

        private async Task<ResultResponse<CreateUserResponseDto>> CreateUserInAuthCore(
            CreateExternalUserCommand command, PnetSystem system, Perfil profile, bool isInternal, CancellationToken cancellationToken)
        {
            
            var user = new User
            {
                UserName = command.Request.Email.Split('@')[0],
                Email = command.Request.Email,
                FullName = command.Request.Name + " " + command.Request.LastName,
                IsInternal = isInternal,
                UserStatesId = 2, // Activo
                CreatedAt = DateTime.UtcNow,
                UpdateAt = null,
                IsRoot = false,
                IsDeleted = false
            };

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

           
            var userPnetSystem = new UserPnetSystem
            {
                UserId = user.Id,
                PNetSystemId = system.Id,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _userPnetSystemRepository.AddAsync(userPnetSystem);
            await _unitOfWork.SaveChangesAsync();

          
            var userPNetSystemProfile = new UserPNetSystemProfile
            {
                UserPNetSystemId = userPnetSystem.Id,
                ProfileId = profile.Id,
                DateFrom = DateTime.UtcNow,
                DateTo = null,
                AssignmentDate = DateTime.UtcNow,
                IsDeleted = false
            };

            await _userPNetSystemProfileRepository.AddAsync(userPNetSystemProfile);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Usuario {Email} creado exitosamente en AuthCore con ID: {UserId}. También se crearon registros en UserPnetSystem (ID: {UserSystemId}) y UserPNetSystemProfile (ID: {UserProfileId})",
               command.Request.Email, user.Id, userPnetSystem.Id, userPNetSystemProfile.Id);

            return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = user.Id,
                Message = "Alta exitosa",
                Success = true
            });
        }
    }
}
