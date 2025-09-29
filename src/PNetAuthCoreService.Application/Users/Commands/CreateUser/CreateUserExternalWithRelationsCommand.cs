using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ILogger<CreateUserExternalWithRelationsCommandHandler> _logger;
        private readonly IConfiguration _configuration;


        public CreateUserExternalWithRelationsCommandHandler(
            IUserRepository userRepository,
            IPNetSystemRepository pnetSystemRepository,
            IUnitOfWork unitOfWork,
            ISecmanApiClient secmanApiClient,
            IDateTimeHelper dateTimeHelper,
            ILogger<CreateUserExternalWithRelationsCommandHandler> logger,
            IConfiguration configuration)

        {
            _userRepository = userRepository;
            _pnetSystemRepository = pnetSystemRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _dateTimeHelper = dateTimeHelper;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<ResultResponse<CreateUserExternalResponseDto>> Handle(CreateExternalUserWithRelationsCommand command, CancellationToken cancellationToken)
        {
            var userSecman= await MapToUserSecman(command);
            _logger.LogInformation("Llamando a Secman con SystemId {SystemId} y ApiKey {ApiKey}", command.PNetSystemId, userSecman.SystemXApiKey);

            var secmanResponse = await _secmanApiClient.CreateUser(userSecman);
           

           if (secmanResponse.Success) {

                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    var user = MapToUser(command);
                    var UsedAddedDB = await _userRepository.AddUserWithRelationsAsync(user);
                    await _unitOfWork.CommitAsync();

                    var response = MapToResponse(UsedAddedDB,userSecman.password);
                    return ResultResponse<CreateUserExternalResponseDto>.Ok(response);
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackAsync();
                    throw new CommandException("Error al guardar datos", ex);

                }
            };


            // Si SecMan falla => devolvemos 400
            var errorDetail = string.Join(" | ", secmanResponse.Errors.Select(e => e.Description));
            throw new RestApiException($"Error en registración: {errorDetail}");

        }

        private async Task<CreateUserSecmanCommand> MapToUserSecman(CreateExternalUserWithRelationsCommand request) 
        {
           var generatePassword = await _secmanApiClient.GeneratePasswordAsync();
            var system = await _pnetSystemRepository.GetByIdAsync(request.PNetSystemId);
            var apiKeyFromDB = system!.SystemXApiKey.Trim();


            // Key desde appsettings
            var keyFromSettings = _configuration["Secman:ApiKey"];

            // Comparación byte a byte
            bool identical = apiKeyFromDB.Length == keyFromSettings!.Length &&
                             apiKeyFromDB.Zip(keyFromSettings, (a, b) => a == b).All(x => x);

            Console.WriteLine($"Keys identical: {identical}");

            // Para ver diferencias más claras
            for (int i = 0; i < Math.Min(apiKeyFromDB.Length, keyFromSettings.Length); i++)
            {
                if (apiKeyFromDB[i] != keyFromSettings[i])
                    Console.WriteLine($"Diferencia en posición {i}: DB='{apiKeyFromDB[i]}', Settings='{keyFromSettings[i]}'");
            }


            return new CreateUserSecmanCommand
            {
                email = request.Email,
                fullname = request.FullName,
                password = generatePassword.Data.Password,
                SystemXApiKey = apiKeyFromDB,
                status_id = 2,
                organization_id = 1,
                comment = "",
                sendPasswordByEmail = 0,
                is_internal = request.IsInternal,
                roles = new List<SecmanRol> 
                { 
                   new SecmanRol()
                   {
                       Id = 93,
                       Name ="admin",
                       IsDefault = false
                   },

                   new SecmanRol()
                   {
                       Id = 94,
                       Name ="user",
                       IsDefault = false
                   }
                }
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

                UserPNetSystems = new List<UserPNetSystem>()
                {
                   new UserPNetSystem
                   {
                    PNetSystemId = request.PNetSystemId,
                    CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                    IsDeleted = false ,
                    UserPNetSystemProfiles = request.Profiles
                        .Select(profileId => new UserPNetSystemProfile
                        {
                            ProfileId = profileId,
                            DateFrom =_dateTimeHelper.ToDateOnly(request.DateFrom),
                            DateTo = _dateTimeHelper.ToDateOnly(request.DateTo),  
                            AssignmentDate = DateTime.UtcNow.ToArgentinaTime(),
                            IsDeleted= false ,

                        })
                        .ToList()
                   }
                }

            };
        }

        private CreateUserExternalResponseDto MapToResponse(User user,string password)
        {
            return new CreateUserExternalResponseDto
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                UserStateId = user.UserStatesId,
                IsDeleted = user.IsDeleted,
                IsInternal = user.IsInternal,
                Password = password,
                PNetSystemId = user.UserPNetSystems!.FirstOrDefault()?.PNetSystemId ?? 0,
                Profiles = user.UserPNetSystems!
                    .SelectMany(ups => ups.UserPNetSystemProfiles!)
                    .Select(usp => usp.Perfil!.Name) //mapeamos el Name del Perfil
                    .ToList()
            };
        }

        
    }
}
