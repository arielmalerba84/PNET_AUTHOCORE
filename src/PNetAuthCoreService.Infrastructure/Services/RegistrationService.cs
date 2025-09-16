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
        private readonly IPNetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        private readonly IUserPNetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<RegistrationService> _logger;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IRegistrationHelperService _helperservice;


        public RegistrationService(IUserRepository userRepository,IUnitOfWork unitOfWork,
           ISecmanApiClient secmanApiClient,ILogger<RegistrationService> logger,
           IPNetSystemRepository netSystemRepository,IPerfilRepository perfilRepository,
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
     
             public async Task<ResultResponse<CreateUserResponseDto>> CreateExternalInAuthCore(CreateExternalUserCommand command,  CancellationToken cancellationToken)
        {

            var user = _helperservice.UserCreateFromExternal(command);
            await _userRepository.AddAsync(user);
          //  await _unitOfWork.SaveChangesAsync();

            await _helperservice.CreateUserPNetSystemProfileFromExternal(user, command);


            return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = user.Id,
                Message = "Alta exitosa",
                Success = true
            });
        }

        public async Task<ResultResponse<CreateUserResponseDto>> CreateInternalInAuthCore(CreateInternalUserCommand command,  CancellationToken cancellationToken)
        {


            var user = _helperservice.UserCreateFromInternal(command);
            await _userRepository.AddAsync(user);
           // await _unitOfWork.SaveChangesAsync();

            await _helperservice.CreateUserPNetSystemProfileFromInternal(user, command);



            return ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = user.Id,
                Message = "Alta exitosa",
                Success = true
            });
        }
    }
}
