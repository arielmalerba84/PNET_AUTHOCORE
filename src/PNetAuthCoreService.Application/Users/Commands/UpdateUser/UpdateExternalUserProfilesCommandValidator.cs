using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Validators
{
    public class UpdateExternalUserProfilesCommandValidator : AbstractValidator<UpdateExternalUserProfilesCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPNetSystemRepository _systemRepository;
        private readonly IPerfilRepository _perfilRepository;

        public UpdateExternalUserProfilesCommandValidator(
            IUserRepository userRepository,
            IPNetSystemRepository systemRepository,
            IPerfilRepository perfilRepository)
        {
            _userRepository = userRepository;
            _systemRepository = systemRepository;
            _perfilRepository = perfilRepository;

            // Validación del UserId (mayor a 0 y existente en DB)
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("El UserId es obligatorio y debe ser mayor a cero.")
                .MustAsync(UserExists).WithMessage(x => $"No se encontró un usuario con Id {x.UserId}");

            // Validación del PNetSystemId (mayor a 0 y existente en DB)
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El PNetSystemId es obligatorio y debe ser mayor a cero.")
                .MustAsync(SystemExists).WithMessage(x => $"No se encontró un sistema con Id {x.PNetSystemId}");

            // Validación de lista (que no esté vacía)
            RuleFor(x => x.Profiles)
                .NotEmpty().WithMessage("Debe asignar al menos un perfil.");

            // Validación individual de cada ProfileId
            RuleForEach(x => x.Profiles)
                .MustAsync(ProfileExists).WithMessage(id => $"El perfil con Id {id} no existe en la base de datos.");


            // Validación de fechas (DateFrom y DateTo coherentes)
            RuleFor(x => x.DateFrom)
                .NotEmpty().WithMessage("La fecha 'Desde' es obligatoria.");

            RuleFor(x => x.DateTo)
                .NotEmpty().WithMessage("La fecha 'Hasta' es obligatoria.")
                .GreaterThan(x => x.DateFrom).WithMessage("La fecha 'Hasta' debe ser posterior a 'Desde'.");

            // Validación de email para usuarios externos
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio para usuarios externos.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.")
                .Must(email => !email.EndsWith("@provincia.net", StringComparison.OrdinalIgnoreCase))
                .WithMessage("El email no puede ser corporativo de provincia.net para usuarios externos.");
        }

        // Verifica que el usuario exista en DB
        private async Task<bool> UserExists(int userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetOneAsync(u => u.Id == userId);
            return user != null;
        }

        // Verifica que el sistema exista en DB
        private async Task<bool> SystemExists(int systemId, CancellationToken cancellationToken)
        {
            var system = await _systemRepository.GetOneAsync(s => s.Id == systemId);
            return system != null;
        }
        private async Task<bool> ProfileExists(int profileId, CancellationToken cancellationToken)
        {
            var profile = await _perfilRepository.GetOneAsync(p => p.Id == profileId);
            return profile != null;
        }
    }
}
