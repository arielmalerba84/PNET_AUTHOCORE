using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Application.Users.Commands.UpdateUser
{
    // Command que llega desde la capa de presentación
    public class UpdateExternalUserProfilesCommand : IRequest<ResultResponse<UpdateExternalUserResponseDto>>
    {
        public int Id { get; set; }
        public int PNetSystemId { get; set; }
        public List<int> Profiles { get; set; } = new List<int>();
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool IsEnabled { get; set; } = true;
        public string? Email { get; set; } // editable solo para externos
    }

    // Handler encargado de ejecutar la lógica
    public class UpdateExternalUserProfilesCommandHandler : IRequestHandler<UpdateExternalUserProfilesCommand, ResultResponse<UpdateExternalUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateExternalUserProfilesCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<UpdateExternalUserResponseDto>> Handle(UpdateExternalUserProfilesCommand command,CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Mapeo del request hacia la entidad User
                var user = await MapToUserAsync(command);

                //evitamos error de trackeo
                _userRepository.ClearTracking();
               
                // 2. Persisto cambios
                await _userRepository.UpdateAsync(user);

                // 3. Mapeo de la entidad hacia el DTO de respuesta
                var response = MapToResponse(user, command.PNetSystemId);

                await _unitOfWork.CommitAsync();

                return ResultResponse<UpdateExternalUserResponseDto>.Ok(response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new CommandException("Error al actualizar perfiles del usuario externo", ex);
            }
        }

        // Convierte el comando en la entidad de dominio (User)
        private async Task<User> MapToUserAsync(UpdateExternalUserProfilesCommand command)
        {
            // Traigo al usuario (incluyendo eliminados lógicamente)
            var user = await _userRepository.GetUserQuery()
                .IgnoreQueryFilters()
                .Include(u => u.UserPNetSystems!)
                    .ThenInclude(s => s.UserPNetSystemProfiles!)
                        .ThenInclude(usp => usp.Perfil)
                .FirstOrDefaultAsync(u => u.Id == command.Id);

            Guard.Against.Null(user, nameof(user));

            // Email editable solo para externos
            if (!string.IsNullOrEmpty(command.Email))
                user.Email = command.Email;

            user.UserPNetSystems ??= new List<UserPNetSystem>();

            // Buscar o crear relación con el sistema
            var system = user.UserPNetSystems
                .FirstOrDefault(s => s.PNetSystemId == command.PNetSystemId);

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

            // Reactivar o desactivar perfiles existentes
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

            // Agregar perfiles nuevos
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

        // Convierte la entidad User en el DTO de respuesta
        private UpdateExternalUserResponseDto MapToResponse(User user, int pNetSystemId)
        {
            var system = user.UserPNetSystems?
                .FirstOrDefault(s => s.PNetSystemId == pNetSystemId);

            var profiles = (system?.UserPNetSystemProfiles ?? new List<UserPNetSystemProfile>())
                .Where(p => !p.IsDeleted && p.Perfil != null)
                .Select(p => p.Perfil!.Name)
                .ToList();

            return new UpdateExternalUserResponseDto
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                UserStateId = user.UserStatesId,
                IsDeleted = user.IsDeleted,
                IsInternal = user.IsInternal,
                PNetSystemId = system?.PNetSystemId ?? 0,
                Profiles = profiles
            };
        }
    }
}
