using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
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
        private readonly IPnetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPnetSystemRepository _userPnetSystemRepository;
        private readonly IUserPnetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<RegistrationService> _logger;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IRegistrationHelperService _helperservice;


        public RegistrationService(IUserRepository userRepository,IUnitOfWork unitOfWork,
           ISecmanApiClient secmanApiClient,ILogger<RegistrationService> logger,
           IPnetSystemRepository netSystemRepository,IPerfilRepository perfilRepository,
           IUserPnetSystemRepository userPnetSystemRepository,
           IUserPnetSystemProfileRepository userPNetSystemProfileRepository, IRegistrationHelperService helperservice)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;
            _netSystemRepository = netSystemRepository;
            _perfilRepository = perfilRepository;
            _userPnetSystemRepository = userPnetSystemRepository;
            _userPNetSystemProfileRepository = userPNetSystemProfileRepository;
            _helperservice = helperservice;
        }
       // public async Task<ResultResponse<CreateUserResponseDto>> CreateExternalInAuthCore(CreateExternalUserCommand command, PnetSystem system, Perfil profile, bool isInternal, CancellationToken cancellationToken)
             public async Task<ResultResponse<CreateUserResponseDto>> CreateExternalInAuthCore(CreateExternalUserCommand command, bool isInternal, CancellationToken cancellationToken)
        {
            //var user = new User
            //{
            //    UserName = command.Request.Email.Split('@')[0],
            //    Email = command.Request.Email,
            //    FullName = command.Request.Name + " " + command.Request.LastName,
            //    IsInternal = isInternal,
            //    UserStatesId = 2, // Activo
            //    CreatedAt = DateTime.UtcNow,
            //    UpdateAt = null,
            //    IsRoot = false,
            //    IsDeleted = false
            //};

            var user = _helperservice.UserCreate(null, command, isInternal);

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();


            await _helperservice.CreateUserPnetSystemProfile(user, null, command);

           

            return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = user.Id,
                Message = "Alta exitosa",
                Success = true
            });
        }

        public async Task<ResultResponse<CreateUserResponseDto>> CreateInternalInAuthCore(CreateInternalUserCommand command, bool isInternal, CancellationToken cancellationToken)
        {
            //var user = new User
            //{
            //    UserName = command.Request.Email.Split('@')[0],
            //    Email = command.Request.Email,
            //    FullName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
            //    command.Request.Email.Split('@')[0].Replace('.', ' ').ToLower()),
            //    IsInternal = isInternal,
            //    UserStatesId = 2, // Activo
            //    CreatedAt = DateTime.UtcNow,
            //    UpdateAt = null,
            //    IsRoot = false,
            //    IsDeleted = false
            //};
            var user = _helperservice.UserCreate(command,null,isInternal);

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();


            await _helperservice.CreateUserPnetSystemProfile(user, command, null);



            return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = user.Id,
                Message = "Alta exitosa",
                Success = true
            });
        }
    }
}
