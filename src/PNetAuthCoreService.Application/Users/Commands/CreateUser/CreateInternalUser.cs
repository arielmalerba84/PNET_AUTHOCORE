using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Application.Common.Enums;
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
        private readonly IRegistrationService _registrationService;
        private readonly IRegistrationHelperService _helperservice;

        
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<CreateInternalUserCommandHandler> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public CreateInternalUserCommandHandler(IUnitOfWork unitOfWork, ISecmanApiClient secmanApiClient,
            ILogger<CreateInternalUserCommandHandler> logger,
           IUserPnetSystemProfileRepository userPNetSystemProfileRepository, IRegistrationService registrationService, IRegistrationHelperService helperservice)


        {

            
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;
            _registrationService = registrationService;
            _helperservice = helperservice;

        }
        public async Task<ResultResponse<CreateUserResponseDto>> Handle(CreateInternalUserCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Verificar usuario en Secman usando el helper
                var verificationResult = await _helperservice.VerifySecmanUserAsync(request.Request.Email);

                // 2. Manejar el resultado de la verificación
                switch (verificationResult.Action)
                {
                    case SecmanUserAction.InvalidState:
                        _logger.LogWarning("Usuario {Email} no puede ser creado: {Message}",
                            request.Request.Email, verificationResult.ErrorMessage);
                        return ResultResponse<CreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.FieldDataInvalid, $"No se pudo completar el alta del usuario. {verificationResult.ErrorMessage}"));

                    case SecmanUserAction.CreateInAuthCoreOnly:
                        var result = await _registrationService.CreateInternalInAuthCore(request, cancellationToken);
                        await _unitOfWork.CommitAsync();
                        return result;

                    case SecmanUserAction.CreateInBothSystems:
                        // Crear en Secman primero
                        //var secmanResult = await _secmanApiClient.CreateUser(_helperservice.CreateSecmanIntUserCommand(request, cancellationToken));

                        //if (!secmanResult.Success)
                        //{
                        //    _logger.LogError("Error al crear usuario en Secman: {Message}", secmanResult.Errors);
                        //    return ResultResponse<CreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.FieldDataInvalid, "Error al crear usuario en Secman"));
                        //}

                        // Luego crear en AuthCore
                        var createResult = await _registrationService.CreateInternalInAuthCore(request, cancellationToken);
                        await _unitOfWork.CommitAsync();
                        return createResult;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "Error inesperado al crear usuario externo: {Email}", request.Request.Email);
                return ResultResponse<CreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.Exception, "No se pudo realizar el alta del usuario: " + ex.Message));
            }

            //await _unitOfWork.BeginTransactionAsync();

            //try
            //{


            //    _logger.LogInformation("Iniciando proceso de alta de usuario interno: {Email}", request.Request.Email);           

            //    // 2. Verificar en Secman
            //    var secmanUsers = await _secmanApiClient.GetSecmanUsers();

            //    if (!secmanUsers.Success)
            //    {
            //        _logger.LogError("Error al obtener usuarios de Secman: {Message}", "error");
            //        return ResultResponse<CreateUserResponseDto>.Failure(  new Error(ErrorCodeResponse.FieldDataInvalid, "Error al comunicarse con Secman"));
            //    }

            //    var secmanUser = secmanUsers.Data?.FirstOrDefault(u =>
            //        u.Email.Equals(request.Request.Email, StringComparison.OrdinalIgnoreCase));

            //    // 3. Manejar los diferentes casos según la existencia en Secman
            //    if (secmanUser != null)
            //    {
            //        // Caso 1: Usuario existe en Secman con estado distinto de 2/3
            //        if (secmanUser.Status != "2" && secmanUser.Status != "3")
            //        {
            //            _logger.LogWarning("Usuario {Email} existe en Secman con estado inválido: {Status}",
            //               request.Request.Email, secmanUser.Status);
            //            return ResultResponse<CreateUserResponseDto>.Failure( new Error(ErrorCodeResponse.FieldDataInvalid,
            //                $"No se pudo completar el alta del usuario. Estado en Secman: {secmanUser.Status}"));
            //        }

            //        // Caso 2: Usuario existe en Secman con estado 2 (activo)
            //        if (secmanUser.Status == "2")
            //        {
            //            var result = await _registrationService.CreateInternalInAuthCore(request, cancellationToken);
            //            await _unitOfWork.CommitAsync();
            //            return result;
            //        }
            //    }

            //    // Caso 3: Usuario no existe en Secman - crear en ambos sistemas
            //    var secmanResult = await _secmanApiClient.CreateUser(_helperservice.CreateSecmanIntUserCommand(request,false ,cancellationToken));

            //    if (!secmanResult.Success)
            //    {
            //        _logger.LogError("Error al crear usuario en Secman: {Message}", "error");
            //        return ResultResponse<CreateUserResponseDto>.Failure( new Error(ErrorCodeResponse.FieldDataInvalid, "Error al crear usuario en Secman"));
            //    }
            //    var createResult = await _registrationService.CreateInternalInAuthCore(request, cancellationToken);
            //    await _unitOfWork.CommitAsync();
            //    return createResult;
            //}
            //catch (Exception ex)
            //{
            //    await _unitOfWork.RollbackAsync();
            //    _logger.LogError(ex, "Error inesperado al crear usuario interno: {Email}", request.Request.Email);
            //    return ResultResponse<CreateUserResponseDto>.Failure( new Error(ErrorCodeResponse.Exception,
            //        "No se pudo realizar el alta del usuario, por favor reintente verificando que los campos sean correctos"));
            //}
        }

    }
}
