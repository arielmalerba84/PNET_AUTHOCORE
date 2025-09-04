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
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<CreateInternalUserCommandHandler> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public CreateInternalUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, ISecmanApiClient secmanApiClient,
            ILogger<CreateInternalUserCommandHandler> logger, IPnetSystemRepository netSystemRepository)


        {

            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;
              _netSystemRepository = netSystemRepository;

        }
        public async Task<ResultResponse<CreateUserResponseDto>> Handle(CreateInternalUserCommand request, CancellationToken cancellationToken)
        {


            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _logger.LogInformation("Iniciando proceso de alta de usuario interno: {Email}", request.Request.Email);



                // 1. Verificar si el usuario ya existe en AuthCore
                var existingUser = await _userRepository.GetOneAsync(r => r.Email.ToLower() == request.Request.Email.ToLower());
                if (existingUser != null)
                {
                    _logger.LogWarning("El usuario {Email} ya existe en AuthCore", request.Request.Email);
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "El usuario ya existe en el sistema"));
                }


                var existingSystem = await _netSystemRepository.GetOneAsync(s => s.SystemCode.ToLower() != request.Request.SystemCode.ToLower());
                if (existingSystem != null)
                {
                    _logger.LogWarning("El sistema {SystemCode} no existe en AuthCore", request.Request.SystemCode);
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "Verifiqe codigo de sistema"));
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
                        var result = await CreateUserInAuthCore(request, true, cancellationToken);
                        await _unitOfWork.CommitAsync();
                        return result;
                    }
                }

                // Caso 3: Usuario no existe en Secman - crear en ambos sistemas
                var createResult = await CreateUserInBothSystems(request, cancellationToken);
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
           CreateInternalUserCommand command, CancellationToken cancellationToken)
        {
            // Crear en Secman primero
            var secmanCommand = new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand
            {
                email = command.Request.Email,
                fullname = command.Request.Email, // Para internos usar email como fullname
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
            return await CreateUserInAuthCore(command, true, cancellationToken);
        }

        private async Task<ResultResponse<CreateUserResponseDto>> CreateUserInAuthCore(
            CreateInternalUserCommand command, bool isInternal, CancellationToken cancellationToken)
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
