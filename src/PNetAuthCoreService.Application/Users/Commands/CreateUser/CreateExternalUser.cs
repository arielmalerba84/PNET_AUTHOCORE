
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
using PNetAuthCoreService.Application.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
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

        private readonly IRegistrationService _registrationService;
     
        private readonly IRegistrationHelperService _helperservice;

        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<CreateExternalUserCommandHandler> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public CreateExternalUserCommandHandler(  IUnitOfWork unitOfWork, ISecmanApiClient secmanApiClient, ILogger<CreateExternalUserCommandHandler> logger,         
           IRegistrationService registrationService,  IRegistrationHelperService helperservice)
        {
          
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;       
            _registrationService = registrationService;
            _helperservice = helperservice;
        }

        public async Task<ResultResponse<CreateUserResponseDto>> Handle(CreateExternalUserCommand request, CancellationToken cancellationToken)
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
                        return ResultResponse<CreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.FieldDataInvalid,$"No se pudo completar el alta del usuario. {verificationResult.ErrorMessage}"));

                    case SecmanUserAction.CreateInAuthCoreOnly:
                        var result = await _registrationService.CreateExternalInAuthCore(request, cancellationToken);
                        await _unitOfWork.CommitAsync();
                        return result;

                    case SecmanUserAction.CreateInBothSystems:
                        // Crear en Secman primero
                        var secmanResult = await _secmanApiClient.CreateUser(_helperservice.CreateSecmanExtUserCommand(request, cancellationToken));

                        if (!secmanResult.Success)
                        {
                            _logger.LogError("Error al crear usuario en Secman: {Message}", secmanResult.Errors);
                            return ResultResponse<CreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.FieldDataInvalid, "Error al crear usuario en Secman"));
                        }

                        // Luego crear en AuthCore
                        var createResult = await _registrationService.CreateExternalInAuthCore(request, cancellationToken);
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

            //    // 2. Verificar en Secman
            //    var secmanUsers = await _secmanApiClient.GetSecmanUsers();

            //    if (!secmanUsers.Success)
            //    {
            //        _logger.LogError("Error al obtener usuarios de Secman: {Message}", "error");
            //        return ResultResponse<CreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.FieldDataInvalid, "Error al comunicarse con Secman"));
            //    }

            //    var secmanUser = secmanUsers.Data?.FirstOrDefault(u =>u.Email.Equals(request.Request.Email, StringComparison.OrdinalIgnoreCase));

            //    // 3. Manejar los diferentes casos según la existencia en Secman
            //    if (secmanUser != null)
            //    {
            //        // Caso 1: Usuario existe en Secman con estado distinto de 2/3
            //        if (secmanUser.Status != SecmanUserStates.Active && secmanUser.Status != SecmanUserStates.Inactive)
            //        {
            //            _logger.LogWarning("Usuario {Email} existe en Secman con estado: {Status}",
            //               request.Request.Email, secmanUser.Status);
            //            return ResultResponse<CreateUserResponseDto>.Failure( new Error(ErrorCodeResponse.FieldDataInvalid, $"No se pudo completar el alta del usuario. Estado en Secman: {secmanUser.Status}"));
            //        }

            //        // Caso 2: Usuario existe en Secman con estado 2 (activo)
            //        // if (secmanUser.Status == "2")
            //        if (secmanUser.Status == SecmanUserStates.Active)
            //        {


            //            var result2 = await _registrationService.CreateExternalInAuthCore(request,  cancellationToken);
            //            await _unitOfWork.CommitAsync();
            //            return result2;
            //        }
            //    }

            //    // Caso 3: Usuario no existe en Secman - crear en ambos sistemas

            //    var secmanResult = await _secmanApiClient.CreateUser(_helperservice.CreateSecmanExtUserCommand(request,false ,cancellationToken));

            //    if (!secmanResult.Success)
            //    {
            //        _logger.LogError("Error al crear usuario en Secman: {Message}", "error");
            //        return ResultResponse<CreateUserResponseDto>.Failure( new Error(ErrorCodeResponse.FieldDataInvalid, "Error al crear usuario en Secman"));
            //    }
            //    var createResult = await _registrationService.CreateExternalInAuthCore(request, cancellationToken);
            //    await _unitOfWork.CommitAsync();
            //    return createResult;
            //}
            //catch (Exception ex)
            //{
            //    await _unitOfWork.RollbackAsync();
            //    _logger.LogError(ex, "Error inesperado al crear usuario interno: {Email}", request.Request.Email);
            //    return ResultResponse<CreateUserResponseDto>.Failure( new Error(ErrorCodeResponse.Exception,
            //        "No se pudo realizar el alta del usuario " + ex.Message));
            //}
        }


    }
}
