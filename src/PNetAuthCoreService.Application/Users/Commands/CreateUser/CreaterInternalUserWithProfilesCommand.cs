using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Common.Services;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateInternalUserWithProfilesCommand : IRequest<ResultResponse<CreateInternalUserResponseDto>>
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; }   = string.Empty ;
        public bool IsInternal { get; set; } = false;
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int PNetSystemId { get; set; }
        public List<int> Profiles { get; set; } = new List<int>();
    }

    public class CreaterInternalUserWithProfilesCommandHandler : IRequestHandler<CreateInternalUserWithProfilesCommand, ResultResponse<CreateInternalUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IPNetSystemRepository _pnetSystemRepository;

        public CreaterInternalUserWithProfilesCommandHandler(IUserRepository userRepository, 
                                                             IUnitOfWork unitOfWork,
                                                             ISecmanApiClient secmanApiClient, 
                                                             IPNetSystemRepository pNetSystemRepository,
                                                             IDateTimeHelper dateTimeHelper)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _dateTimeHelper = dateTimeHelper;
            _pnetSystemRepository = pNetSystemRepository;
        }

        public async Task<ResultResponse<CreateInternalUserResponseDto>> Handle(CreateInternalUserWithProfilesCommand command, CancellationToken cancellationToken)
        {
            //Lo mapeamos para crearlo en Secman
            var userSecman = await MapToUserSecman(command);
            var secmanResponse = await _secmanApiClient.CreateUser(userSecman);

            //si esta todo ok lo insertamos en la DB
            if (secmanResponse.Success)
            {

                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    var user = MapToUser(command);
                    var UsedAddedDB = await _userRepository.AddUserWithRelationsAsync(user);
                    
                    var response = MapToResponse(UsedAddedDB);
                    return ResultResponse<CreateInternalUserResponseDto>.Ok(response);
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackAsync();
                    throw new CommandException("Error al guardar datos", ex);

                }
            }
            ;


            return new ResultResponse<CreateInternalUserResponseDto>()
            {
                Data = null!,
                Success = false,
                Errors = secmanResponse.Errors
            };

        }

        private async Task<CreateUserSecmanCommand> MapToUserSecman(CreateInternalUserWithProfilesCommand request)
        {
            var generatePassword = await _secmanApiClient.GeneratePasswordAsync();
            var system = await _pnetSystemRepository.GetByIdAsync(request.PNetSystemId);
            return new CreateUserSecmanCommand
            {
                email = request.Email,
                fullname = "",
                password = generatePassword.Data.Password,
                SystemXApiKey = system!.SystemXApiKey.Trim(),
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

        private User MapToUser(CreateInternalUserWithProfilesCommand request)
        {
            return new User
            {
                UserName = request.Email,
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
                            DateFrom = _dateTimeHelper.ToDateOnly(request.DateFrom), // solo fecha
                            DateTo = _dateTimeHelper.ToDateOnly(request.DateTo),     // solo fecha
                            AssignmentDate = DateTime.UtcNow.ToArgentinaTime(),       // mantiene hora real
                            IsDeleted= false ,

                        })
                        .ToList()
                   }
                }

            };
        }

        private CreateInternalUserResponseDto MapToResponse(User user)
        {
            return new CreateInternalUserResponseDto
            {
                Email = user.Email,
                UserStateId = user.UserStatesId,
                IsDeleted = user.IsDeleted,
                IsInternal = user.IsInternal,
                PNetSystemId = user.UserPNetSystems!.FirstOrDefault()?.PNetSystemId ?? 0,
                Profiles = user.UserPNetSystems!
                    .SelectMany(ups => ups.UserPNetSystemProfiles!)
                    .Select(usp => usp.Perfil!.Name) //mapeamos el Name del Perfil
                    .ToList()
            };
        }



    }
}