using Azure.Core;
using MediatR;
using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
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

        public Application.Security.Commands.CreateUser.CreateUserCommand CreateSecmanExtUserCommand(CreateExternalUserCommand command, bool Isinternal, CancellationToken cancellationToken)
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
                is_internal = Isinternal,
                roles = _secmanApiClient.GetSecmanRoles().Result.Data.Roles

            };

            return secmanCommand;
        }

        public Application.Security.Commands.CreateUser.CreateUserCommand CreateSecmanIntUserCommand(CreateInternalUserCommand command, bool Isinternal, CancellationToken cancellationToken)
        {
            var secmanCommand = new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand
            {
                email = command.Request.Email,
                //fullname = string.Concat(command.Request.Name, " ", command.Request.LastName),
                fullname = string.Empty,
                password = _secmanApiClient.GeneratePasswordAsync().Result.Data.Password,
                status_id = 2, // Activo
                organization_id = 1, // ProvincialNET (valor por defecto)
                comment = "Usuario externo creado automáticamente",
                send_password_by_email = 0, // No enviar por email
                is_internal = Isinternal,
                roles = _secmanApiClient.GetSecmanRoles().Result.Data.Roles

            };

            return secmanCommand;
        }


        public User UserCreate(CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser,bool IsInternal)
        {
            string  username, email, fullname;

            if (intUser != null)
            {
              
                fullname = intUser.Request.SystemCode;
                email = intUser.Request.Email;
                username = intUser.Request.Email.Split('@')[0]; 
            }
            else
            {
               
                fullname = extUser!.Request.Name + " " + extUser.Request.LastName;
                email = extUser.Request.Email;
                username = extUser.Request.Email.Split('@')[0]; 
            }




            var newUser = new User
            {
                UserName = username,
                Email = email,
                FullName = fullname,
                IsInternal = IsInternal,
                UserStatesId = 2, // Activo
                CreatedAt = DateTime.UtcNow,
                UpdateAt = null,
                IsRoot = false,
                IsDeleted = false

            };


            return newUser;

        }

        public async Task CreateUserPnetSystemProfile(User user, CreateInternalUserCommand? intUser, CreateExternalUserCommand? extUser)
        {
            string profileCode, systemCode, email, username;

            if (intUser != null)
            {
                profileCode = intUser.Request.ProfileCode;
                systemCode = intUser.Request.SystemCode;
                email = intUser.Request.Email;
                username = intUser.Request.Email.Split('@')[0]; // Ajusta según la propiedad real
            }
            else
            {
                profileCode = extUser!.Request.ProfileCode;
                systemCode = extUser.Request.SystemCode;
                email = extUser.Request.Email;
                username = extUser.Request.Email.Split('@')[0]; // Ajusta según la propiedad real
            }

            var existingUserEmail = await _userRepository.GetOneAsync(r => r.Email.ToLower() == email.ToLower());
          

            var existingUserName = await _userRepository.GetOneAsync(r => r.UserName.ToLower() == username.ToLower());
           


            var existingSystem = await _netSystemRepository.GetOneAsync(s => s.SystemCode.ToLower() == systemCode.ToLower());
           

            var existingProfile = await _perfilRepository.GetOneAsync(s => s.ProfileCode.ToLower() == profileCode.ToLower());
           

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

        
    }
}
