using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateInternalUserCommand : IRequest<ResultResponse<CreateUserResponseDto>>//IRequest<ResultResponse<InternalUserDto>>
    {

       public InternalUserDto Request { get; }

        public CreateInternalUserCommand(InternalUserDto request)
        {
            Request = request;

        }
    }

    public class CreateInternalUserCommandHandler : IRequestHandler<CreateInternalUserCommand, ResultResponse<CreateUserResponseDto>>
    {

        private readonly IUserRepository _userRepository;
        private readonly IPnetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPnetSystemRepository _userPnetSystemRepository;
        private readonly IUserPnetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<CreateInternalUserCommandHandler> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public CreateInternalUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, ISecmanApiClient secmanApiClient,
            ILogger<CreateInternalUserCommandHandler> logger, IPnetSystemRepository netSystemRepository, IPerfilRepository perfilRepository,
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
        public async Task<ResultResponse<CreateUserResponseDto>> Handle(CreateInternalUserCommand request, CancellationToken cancellationToken)
        {


            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _logger.LogInformation("Iniciando proceso de alta de usuario interno: {Email}", request.Request.Email);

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
                    "No se pudo realizar el alta del usuario, por favor reintente verificando que los campos sean correctos"));
            }
        }

        private async Task<ResultResponse<CreateUserResponseDto>> CreateUserInBothSystems(
           CreateInternalUserCommand command, PnetSystem system, Perfil profile, CancellationToken cancellationToken)
        {
           
            // Crear en Secman primero
            var secmanCommand = new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand
            {
                email = command.Request.Email,
                fullname = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
    command.Request.Email.Split('@')[0].Replace('.', ' ').ToLower()), 
                password = _secmanApiClient.GeneratePasswordAsync().Result.Data.Password,
                status_id = 2, // Activo
                organization_id = 1, // ProvincialNET (valor por defecto)
                comment = "Usuario interno creado automáticamente",
                send_password_by_email = 0, // No enviar por email
                is_internal = true,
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

            //var secmanResult = await _secmanApiClient.CreateUser(secmanCommand);

            //if (!secmanResult.Success)
            //{
            //    _logger.LogError("Error al crear usuario en Secman: {Message}", "error");
            //    return ResultResponse<CreateUserResponseDto>.Failure(
            //        new Error(ErrorCodeResponse.FieldDataInvalid, "Error al crear usuario en Secman"));
            //}

            // Crear en AuthCore
            return await CreateUserInAuthCore(command, system, profile, false, cancellationToken);
        
        }

        private async Task<ResultResponse<CreateUserResponseDto>> CreateUserInAuthCore(
            CreateInternalUserCommand command, PnetSystem system, Perfil profile, bool isInternal, CancellationToken cancellationToken)
        {
            // Lógica para crear usuario en AuthCore
            var user = new User
            {
                UserName = command.Request.Email,
                Email = command.Request.Email,
                FullName = command.Request.Email, // Para internos usar email como fullname
                IsInternal = isInternal,
                UserStatesId = 2, // Activo
                CreatedAt = DateTime.UtcNow,
                UpdateAt = null,
                IsRoot = false,
               // IsEnabled = true,
                IsDeleted = false
            };

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Usuario {Email} creado exitosamente en AuthCore con ID: {UserId}",
                command.Request.Email, user.Id);

            return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = user.Id,
                Message = "Alta exitosa",
                Success = true
            });
        }
    }
}
