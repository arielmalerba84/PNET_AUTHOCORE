using Azure.Core;
using MediatR;
using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Common.Enums;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Error = PNet.Framework.Aplication.Common.Wrappers.Error;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class RegistrationHelperService : IRegistrationHelperService
    {

        private readonly IUserRepository _userRepository;
        private readonly IPnetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPnetSystemRepository _userPnetSystemRepository;
        private readonly IUserPnetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<RegistrationService> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public RegistrationHelperService(IUserRepository userRepository, IUnitOfWork unitOfWork,
           ISecmanApiClient secmanApiClient, ILogger<RegistrationService> logger,
           IPnetSystemRepository netSystemRepository, IPerfilRepository perfilRepository,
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

        public Application.Security.Commands.CreateUser.CreateUserCommand CreateSecmanExtUserCommand(CreateExternalUserCommand command, CancellationToken cancellationToken)
        {
            var secmanCommand = new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand
            {
                email = command.Request.Email,
                fullname = string.Concat(command.Request.Name, " ", command.Request.LastName),
                //fullname = string.Empty,
                password = _secmanApiClient.GeneratePasswordAsync().Result.Data.Password,
                status_id = 2, // Activo
                organization_id = 1, // ProvincialNET (valor por defecto)
                comment = "Usuario externo creado automáticamente",
                send_password_by_email = 0, // No enviar por email
                is_internal = command.Request.IsInternal,
                roles = _secmanApiClient.GetSecmanRoles().Result.Data.Roles

            };

            return secmanCommand;
        }

        public Application.Security.Commands.CreateUser.CreateUserCommand CreateSecmanIntUserCommand(CreateInternalUserCommand command,  CancellationToken cancellationToken)
        {
            var secmanCommand = new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand
            {
                email = command.Request.Email,
                fullname = command.Request.Email.Split('@')[0],
                //fullname = string.Empty,
                password = _secmanApiClient.GeneratePasswordAsync().Result.Data.Password,
                status_id = 2, // Activo
                organization_id = 1, // ProvincialNET (valor por defecto)
                comment = "Usuario externo creado automáticamente",
                send_password_by_email = 0, // No enviar por email
                is_internal = command.Request.IsInternal,
                roles = _secmanApiClient.GetSecmanRoles().Result.Data.Roles

            };

            return secmanCommand;
        }
        public User UserCreate(IUserCreationData userData)
        {
            string username = userData.Email.Split('@')[0];
            string fullname = userData.IsInternal ?
                userData.Email.Split('@')[0] :
                $"{((IExternalUserCreationData)userData).Name} {((IExternalUserCreationData)userData).LastName}";

            return new User
            {
                UserName = username,
                Email = userData.Email,
                FullName = fullname,
                IsInternal = userData.IsInternal,
                UserStatesId = 2, // Activo
                CreatedAt = DateTime.UtcNow,
                UpdateAt = null,
                IsRoot = false,
                IsDeleted = false
            };
        }


        public async Task CreateUserPnetSystemProfile(User user, IUserCreationData userData)
        {
            var existingSystem = await _netSystemRepository.GetOneAsync(s =>
                s.SystemCode.ToLower() == userData.SystemCode.ToLower());

            var existingProfile = await _perfilRepository.GetOneAsync(s =>
                s.ProfileCode.ToLower() == userData.ProfileCode.ToLower());

            var userPnetSystem = new UserPnetSystem
            {
                UserId = user.Id,
                PNetSystemId = existingSystem!.Id,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _userPnetSystemRepository.AddAsync(userPnetSystem);
            await _unitOfWork.SaveChangesAsync();

            var userPNetSystemProfile = new UserPNetSystemProfile
            {
                UserPNetSystemId = userPnetSystem.Id,
                ProfileId = existingProfile!.Id,
                DateFrom = DateTime.UtcNow,
                DateTo = null,
                AssignmentDate = DateTime.UtcNow,
                IsDeleted = false
            };

            await _userPNetSystemProfileRepository.AddAsync(userPNetSystemProfile);
            await _unitOfWork.SaveChangesAsync();
        }

        // Métodos específicos para cada tipo de comando
        public User UserCreateFromExternal(CreateExternalUserCommand command)
        {
            return UserCreate(command.Request);
        }

        public User UserCreateFromInternal(CreateInternalUserCommand command)
        {
            return UserCreate(command.Request);
        }

        public async Task CreateUserPnetSystemProfileFromExternal(User user, CreateExternalUserCommand command)
        {
            await CreateUserPnetSystemProfile(user, command.Request);
        }

        public async Task CreateUserPnetSystemProfileFromInternal(User user, CreateInternalUserCommand command)
        {
            await CreateUserPnetSystemProfile(user, command.Request);
        }

        //public User UserCreate(CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser, bool IsInternal)
        //{
        //    string username, email, fullname;

        //    if (intUser != null)
        //    {

        //        fullname = intUser.Request.SystemCode;
        //        email = intUser.Request.Email;
        //        username = intUser.Request.Email.Split('@')[0];
        //    }
        //    else
        //    {

        //        fullname = extUser!.Request.Name + " " + extUser.Request.LastName;
        //        email = extUser.Request.Email;
        //        username = extUser.Request.Email.Split('@')[0];
        //    }




        //    var newUser = new User
        //    {
        //        UserName = username,
        //        Email = email,
        //        FullName = fullname,
        //        IsInternal = IsInternal,
        //        UserStatesId = 2, // Activo
        //        CreatedAt = DateTime.UtcNow,
        //        UpdateAt = null,
        //        IsRoot = false,
        //        IsDeleted = false

        //    };


        //    return newUser;

        //}

        //public async Task CreateUserPnetSystemProfile(User user, CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser)
        //{
        //    string profileCode, systemCode, email, username;

        //    if (intUser != null)
        //    {
        //        profileCode = intUser.Request.ProfileCode;
        //        systemCode = intUser.Request.SystemCode;
        //        email = intUser.Request.Email;
        //        username = intUser.Request.Email.Split('@')[0]; // Ajusta según la propiedad real
        //    }
        //    else
        //    {
        //        profileCode = extUser!.Request.ProfileCode;
        //        systemCode = extUser.Request.SystemCode;
        //        email = extUser.Request.Email;
        //        username = extUser.Request.Email.Split('@')[0]; // Ajusta según la propiedad real
        //    }

        //    var existingUserEmail = await _userRepository.GetOneAsync(r => r.Email.ToLower() == email.ToLower());


        //    var existingUserName = await _userRepository.GetOneAsync(r => r.UserName.ToLower() == username.ToLower());



        //    var existingSystem = await _netSystemRepository.GetOneAsync(s => s.SystemCode.ToLower() == systemCode.ToLower());


        //    var existingProfile = await _perfilRepository.GetOneAsync(s => s.ProfileCode.ToLower() == profileCode.ToLower());


        //    var userPnetSystem = new UserPnetSystem
        //    {
        //        UserId = user.Id,
        //        PNetSystemId = existingSystem!.Id,
        //        CreatedAt = DateTime.UtcNow,
        //        IsDeleted = false
        //    };

        //    await _userPnetSystemRepository.AddAsync(userPnetSystem);
        //    await _unitOfWork.SaveChangesAsync();


        //    var userPNetSystemProfile = new UserPNetSystemProfile
        //    {
        //        UserPNetSystemId = userPnetSystem.Id,
        //        ProfileId = existingProfile!.Id,
        //        DateFrom = DateTime.UtcNow,
        //        DateTo = null,
        //        AssignmentDate = DateTime.UtcNow,
        //        IsDeleted = false
        //    };

        //    await _userPNetSystemProfileRepository.AddAsync(userPNetSystemProfile);
        //    await _unitOfWork.SaveChangesAsync();
        //}


        public async Task<SecmanUserVerificationResult> VerifySecmanUserAsync(string email)
        {
            try
            {
                // 1. Obtener usuarios de Secman
                var secmanUsers = await _secmanApiClient.GetSecmanUsers();

                if (!secmanUsers.Success)
                {
                    return new SecmanUserVerificationResult
                    {
                        Action = SecmanUserAction.InvalidState,
                        ErrorMessage = "Error al obtener usuarios de Secman"
                    };
                }

                // 2. Buscar usuario por email
                var secmanUser = secmanUsers.Data?.FirstOrDefault(u =>
                    u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

                // 3. Determinar acción basada en el estado
                if (secmanUser == null)
                {
                    return new SecmanUserVerificationResult
                    {
                        Action = SecmanUserAction.CreateInBothSystems
                    };
                }

                if (secmanUser.Status != SecmanUserStates.Active &&
                    secmanUser.Status != SecmanUserStates.Inactive)
                {
                    return new SecmanUserVerificationResult
                    {
                        Action = SecmanUserAction.InvalidState,
                        User = secmanUser,
                        ErrorMessage = $"Usuario existe en Secman con estado inválido: {secmanUser.Status}"
                    };
                }

                if (secmanUser.Status == SecmanUserStates.Active)
                {
                    return new SecmanUserVerificationResult
                    {
                        Action = SecmanUserAction.CreateInAuthCoreOnly,
                        User = secmanUser
                    };
                }

                // Si está inactivo, consideramos estado inválido para creación
                return new SecmanUserVerificationResult
                {
                    Action = SecmanUserAction.InvalidState,
                    User = secmanUser,
                    ErrorMessage = $"Usuario existe en Secman con estado inactivo: {secmanUser.Status}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al verificar usuario en Secman: {Email}", email);
                return new SecmanUserVerificationResult
                {
                    Action = SecmanUserAction.InvalidState,
                    ErrorMessage = $"Error inesperado: {ex.Message}"
                };
            }
        }
    }
}
