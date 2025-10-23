using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.UpdateUser
{
    public class UpdateInternalUserProfilesCommand : IRequest<ResultResponse<UpdateInternalUserResponseDto>>
    {
        public int Id { get; set; }
        public int PNetSystemId { get; set; }
        public List<int> Profiles { get; set; } = new List<int>();
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool IsEnabled { get; set; } = true;
    }

    public class UpdateInternalUserProfilesCommandHandler : IRequestHandler<UpdateInternalUserProfilesCommand, ResultResponse<UpdateInternalUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateInternalUserProfilesCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<UpdateInternalUserResponseDto>> Handle(UpdateInternalUserProfilesCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var user = await MapToUserAsync(command);

                //evitamos error de trackeo
                _userRepository.ClearTracking();

                await _userRepository.UpdateAsync(user);

                var response = MapToResponse(user, command.PNetSystemId);

                await _unitOfWork.CommitAsync();

                return ResultResponse<UpdateInternalUserResponseDto>.Ok(response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new CommandException("Error al actualizar perfiles del usuario", ex);
            }
        }

        private async Task<User> MapToUserAsync(UpdateInternalUserProfilesCommand command)
        {
            // Traer todos los perfiles, incluyendo los eliminados lógicamente
            var user = await _userRepository.GetUserQuery()
                .IgnoreQueryFilters()
                .Include(u => u.UserPNetSystems!)
                    .ThenInclude(s => s.UserPNetSystemProfiles!)
                        .ThenInclude(usp => usp.Perfil)
                .FirstOrDefaultAsync(u => u.Id == command.Id);

            Guard.Against.Null(user, nameof(user));

            user.UserPNetSystems ??= new List<UserPNetSystem>();

            // Buscar o crear el sistema
            var system = user.UserPNetSystems.FirstOrDefault(s => s.PNetSystemId == command.PNetSystemId);
            if (system == null)
            {
                system = new UserPNetSystem
                {
                    PNetSystemId = command.PNetSystemId,
                    CreatedAt = DateTime.Now,
                    IsDeleted = !command.IsEnabled,
                    UserPNetSystemProfiles = new List<UserPNetSystemProfile>()
                };
                user.UserPNetSystems.Add(system);
            }
            else
            {
                system.IsDeleted = !command.IsEnabled;
                system.UserPNetSystemProfiles ??= new List<UserPNetSystemProfile>();
            }

            var existingProfiles = system.UserPNetSystemProfiles.ToList();

            // Reactivar perfiles existentes o desactivar los que ya no vienen
            foreach (var profile in existingProfiles)
            {
                if (command.Profiles.Contains(profile.ProfileId))
                {
                    profile.IsDeleted = false;
                    profile.DateFrom = command.DateFrom ?? profile.DateFrom;
                    profile.DateTo = command.DateTo ?? profile.DateTo;
                }
                else
                {
                    profile.IsDeleted = true;
                }
            }

            // Agregar nuevos perfiles que no existían
            var existingIds = existingProfiles.Select(p => p.ProfileId).ToHashSet();
            foreach (var profileId in command.Profiles.Where(p => !existingIds.Contains(p)))
            {
                system.UserPNetSystemProfiles.Add(new UserPNetSystemProfile
                {
                    ProfileId = profileId,
                    DateFrom = command.DateFrom ?? DateTime.Now,
                    DateTo = command.DateTo,
                    AssignmentDate = DateTime.Now,
                    IsDeleted = false
                });
            }

            return user;
        }

        private UpdateInternalUserResponseDto MapToResponse(User user, int pNetSystemId)
        {
            var system = user.UserPNetSystems?.FirstOrDefault(s => s.PNetSystemId == pNetSystemId);

            if (system == null)
            {
                return new UpdateInternalUserResponseDto
                {
                    Email = user.Email,
                    UserStateId = user.UserStatesId,
                    IsDeleted = user.IsDeleted,
                    IsInternal = user.IsInternal,
                    PNetSystemId = 0,
                    Profiles = new List<string>()
                };
            }

            var profiles = (system.UserPNetSystemProfiles ?? new List<UserPNetSystemProfile>())
                            .Where(p => !p.IsDeleted && p.Perfil != null)
                            .Select(p => p.Perfil!.Name)
                            .ToList();

            return new UpdateInternalUserResponseDto
            {
                Email = user.Email,
                UserStateId = user.UserStatesId,
                IsDeleted = user.IsDeleted,
                IsInternal = user.IsInternal,
                PNetSystemId = system.PNetSystemId,
                Profiles = profiles
            };
        }
    }
}
