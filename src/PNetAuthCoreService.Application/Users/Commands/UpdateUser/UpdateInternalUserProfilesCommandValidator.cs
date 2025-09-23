using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Validators
{
    public class UpdateInternalUserProfilesCommandValidator : AbstractValidator<UpdateInternalUserProfilesCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPNetSystemRepository _systemRepository;
        private readonly IPerfilRepository _perfilRepository;

        public UpdateInternalUserProfilesCommandValidator(
            IUserRepository userRepository,
            IPNetSystemRepository systemRepository,
            IPerfilRepository perfilRepository)
        {
            _userRepository = userRepository;
            _systemRepository = systemRepository;
            _perfilRepository = perfilRepository;

            // Validación del UserId
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("El UserId es obligatorio y debe ser mayor a cero.")
                .MustAsync(UserExists).WithMessage(x => $"No se encontró un usuario con Id {x.UserId}");

            // Validación del PNetSystemId
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El PNetSystemId es obligatorio y debe ser mayor a cero.")
                .MustAsync(SystemExists).WithMessage(x => $"No se encontró un sistema con Id {x.PNetSystemId}");

            // Validación de perfiles (lista no vacía + cada perfil debe existir en DB)
            RuleFor(x => x.Profiles)
                .NotEmpty().WithMessage("Debe asignar al menos un perfil.");

            RuleForEach(x => x.Profiles)
                .MustAsync(ProfileExists).WithMessage(id => $"El perfil con Id {id} no existe en la base de datos.");

            // Validación de fechas
            RuleFor(x => x.DateFrom)
                .NotEmpty().WithMessage("La fecha 'Desde' es obligatoria.")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("La fecha 'Desde' no puede ser futura.");

            RuleFor(x => x.DateTo)
                .NotEmpty().WithMessage("La fecha 'Hasta' es obligatoria.")
                .GreaterThan(x => x.DateFrom).WithMessage("La fecha 'Hasta' debe ser posterior a 'Desde'.");
        }

        // Verifica que el usuario exista en la base
        private async Task<bool> UserExists(int userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetOneAsync(u => u.Id == userId);
            return user != null;
        }

        // Verifica que el sistema exista en la base
        private async Task<bool> SystemExists(int systemId, CancellationToken cancellationToken)
        {
            var system = await _systemRepository.GetOneAsync(s => s.Id == systemId);
            return system != null;
        }

        // Verifica que cada perfil exista en la base
        private async Task<bool> ProfileExists(int profileId, CancellationToken cancellationToken)
        {
            var profile = await _perfilRepository.GetOneAsync(p => p.Id == profileId);
            return profile != null;
        }
    }
}
