using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class RegistrationService : IRegistrationService
    {

        private readonly IUserRepository _userRepository;
        private readonly IPNetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        private readonly IUserPNetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<RegistrationService> _logger;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IRegistrationHelperService _helperservice;


        public RegistrationService(IUserRepository userRepository, IUnitOfWork unitOfWork,
           ISecmanApiClient secmanApiClient, ILogger<RegistrationService> logger,
           IPNetSystemRepository netSystemRepository, IPerfilRepository perfilRepository,
           IUserPNetSystemRepository userPNetSystemRepository,
           IUserPNetSystemProfileRepository userPNetSystemProfileRepository, IRegistrationHelperService helperservice)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;
            _netSystemRepository = netSystemRepository;
            _perfilRepository = perfilRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
            _userPNetSystemProfileRepository = userPNetSystemProfileRepository;
            _helperservice = helperservice;
        }

        public async Task<ResultResponse<CreateUserResponseDto>> CreateExternalInAuthCore(CreateExternalUserCommand command, CancellationToken cancellationToken)
        {

            return await CreateOrUpdateUserWithRelations(command.Request, true);
        }

        public async Task<ResultResponse<CreateUserResponseDto>> CreateInternalInAuthCore(CreateInternalUserCommand command, CancellationToken cancellationToken)
        {


            return await CreateOrUpdateUserWithRelations(command.Request, true);
        }

        private async Task<ResultResponse<CreateUserResponseDto>> CreateOrUpdateUserWithRelations(IUserCreationData userData, bool isExternal)
        {
            try
            {
                // 1. Buscar usuario existente por email
                var existingUser = await _userRepository.GetOneAsync(u =>
                    u.Email.ToLower() == userData.Email.ToLower() && !u.IsDeleted);

                // 2. Verificar que el sistema existe
                var system = await _netSystemRepository.GetOneAsync(s =>
                    s.SystemCode.ToLower() == userData.SystemCode.ToLower() && !s.IsDeleted);

                if (system == null)
                {
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "Sistema no encontrado"));
                }

                // 3. Verificar que el perfil existe
                var profile = await _perfilRepository.GetOneAsync(p =>
                    p.ProfileCode.ToLower() == userData.ProfileCode.ToLower() && !p.IsDeleted);

                if (profile == null)
                {
                    return ResultResponse<CreateUserResponseDto>.Failure(
                        new Error(ErrorCodeResponse.FieldDataInvalid, "Perfil no encontrado"));
                }

                User user;
             

                if (existingUser == null)
                {
                    // Crear nuevo usuario
                    user = isExternal ?
                        _helperservice.UserCreateFromExternal(new CreateExternalUserCommand((ExternalUserDto)userData)) :
                        _helperservice.UserCreateFromInternal(new CreateInternalUserCommand((InternalUserDto)userData));

                    await _userRepository.AddAsync(user);
                   
                }
                else
                {
                    user = existingUser;
                }

                // 4. Manejar relaciones usuario-sistema-perfil
                var relationResult = await HandleUserSystemProfileRelations(user, system, profile);
                if (!relationResult.Success)
                {
                    return ResultResponse<CreateUserResponseDto>.Failure(relationResult.Errors);
                }

                

                return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
                {
                    UserId = user.Id,
                          Message = "Alta exitosa",
                         Success = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear/actualizar usuario con relaciones: {Email}", userData.Email);
                return ResultResponse<CreateUserResponseDto>.Failure(
                    new Error(ErrorCodeResponse.Exception, "Error al procesar el usuario: " + ex.Message));
            }
        }

        private async Task<ResultResponse<bool>> HandleUserSystemProfileRelations(User user, PNetSystem system, Perfil profile)
        {
            // 1. Buscar relación usuario-sistema existente
            var userSystem = await _userPNetSystemRepository.GetOneAsync(us =>
                us.UserId == user.Id &&
                us.PNetSystemId == system.Id &&
                !us.IsDeleted);

            if (userSystem == null)
            {
                // Crear nueva relación usuario-sistema
                userSystem = new UserPNetSystem
                {
                    UserId = user.Id,
                    PNetSystemId = system.Id,
                    CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                    IsDeleted = false
                };
                await _userPNetSystemRepository.AddAsync(userSystem);

                // Crear relación usuario-sistema-perfil
                var userSystemProfile = new UserPNetSystemProfile
                {
                    UserPNetSystemId = userSystem.Id,
                    ProfileId = profile.Id,
                    DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                    DateTo = null,
                    AssignmentDate = DateTime.UtcNow.ToArgentinaTime(),
                    IsDeleted = false
                };
                await _userPNetSystemProfileRepository.AddAsync(userSystemProfile);

                return ResultResponse<bool>.Ok(true);
              
            }
            else
            {
                // 2. Verificar si ya existe la relación con el perfil
                var existingProfile = await _userPNetSystemProfileRepository.GetOneAsync(usp =>
                    usp.UserPNetSystemId == userSystem.Id &&
                    usp.ProfileId == profile.Id &&
                    !usp.IsDeleted);

                if (existingProfile == null)
                {
                    // Crear solo la relación con el perfil
                    var userSystemProfile = new UserPNetSystemProfile
                    {
                        UserPNetSystemId = userSystem.Id,
                        ProfileId = profile.Id,
                        DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                        DateTo = null,
                        AssignmentDate = DateTime.UtcNow.ToArgentinaTime(),
                        IsDeleted = false
                    };
                    await _userPNetSystemProfileRepository.AddAsync(userSystemProfile);

                    return ResultResponse<bool>.Ok(true);
                }
                else
                {
                    // Ya existe la relación completa
                    return ResultResponse<bool>.Ok(true);
                }
            }
        }
    }
    }
