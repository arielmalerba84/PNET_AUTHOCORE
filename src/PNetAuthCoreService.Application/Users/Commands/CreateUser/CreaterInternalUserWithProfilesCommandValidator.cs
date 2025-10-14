using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Validators
{
    public class CreateInternalUserWithProfilesCommandValidator : AbstractValidator<CreateInternalUserWithProfilesCommand>
    {
        private readonly IPNetSystemRepository _systemRepository;
        private readonly IPerfilRepository _perfilRepository;

        public CreateInternalUserWithProfilesCommandValidator(
            IPNetSystemRepository systemRepository,
            IPerfilRepository perfilRepository)
        {
            _systemRepository = systemRepository;
            _perfilRepository = perfilRepository;

            // Validación de Email (obligatorio y con formato válido)
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio para usuarios internos.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.");

            // Validación del PNetSystemId (mayor a 0 y existente en DB)
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El PNetSystemId es obligatorio y debe ser mayor a cero.")
                .MustAsync(SystemExists).WithMessage(x => $"No se encontró un sistema con Id {x.PNetSystemId}");

            // Validación de perfiles (lista no vacía)
            RuleFor(x => x.Profiles)
                .NotEmpty().WithMessage("Debe asignar al menos un perfil.");

            // Validación individual de cada ProfileId
            RuleForEach(x => x.Profiles)
                .MustAsync(ProfileExists).WithMessage(id => $"El perfil con Id {id} no existe en la base de datos.");

            // Validación de fechas
            RuleFor(x => x.DateFrom)
                .NotEmpty().WithMessage("La fecha 'Desde' es obligatoria.");

            RuleFor(x => x.DateTo)
                .NotEmpty().WithMessage("La fecha 'Hasta' es obligatoria.")
                .GreaterThan(x => x.DateFrom).WithMessage("La fecha 'Hasta' debe ser posterior a 'Desde'.");
        }

        // Verifica que el sistema exista en DB
        private async Task<bool> SystemExists(int systemId, CancellationToken cancellationToken)
        {
            var system = await _systemRepository.GetOneAsync(s => s.Id == systemId);
            return system != null;
        }

        // Verifica que cada perfil exista en DB
        private async Task<bool> ProfileExists(int profileId, CancellationToken cancellationToken)
        {
            var profile = await _perfilRepository.GetOneAsync(p => p.Id == profileId);
            return profile != null;
        }
    }
}
