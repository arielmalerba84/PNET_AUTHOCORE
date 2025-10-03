using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace PNetAuthCoreService.Application.Users.Validators
{
    public class CreateExternalUserWithRelationsCommandValidator : AbstractValidator<CreateExternalUserWithRelationsCommand>
    {
        private readonly IPNetSystemRepository _systemRepository;
        private readonly IPerfilRepository _perfilRepository;

        public CreateExternalUserWithRelationsCommandValidator(
            IPNetSystemRepository systemRepository,
            IPerfilRepository perfilRepository)
        {
            _systemRepository = systemRepository;
            _perfilRepository = perfilRepository;

            // Validar que IsInternal siempre sea false
            RuleFor(x => x.IsInternal)
                .Equal(false).WithMessage("El usuario externo debe tener IsInternal = false.");

            // Validación de Email (obligatorio, válido y no corporativo)
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio para usuarios externos.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.")
                .Must(email => !email.EndsWith("@provincia.net", StringComparison.OrdinalIgnoreCase))
                .WithMessage("El email no puede ser corporativo (@provincia.net) para usuarios externos.");

            // Validación de UserName (igual a Email)
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("El UserName es obligatorio para usuarios externos.")
                .Must((command, userName) => userName.Equals(command.Email, StringComparison.OrdinalIgnoreCase))
                .WithMessage("El UserName debe ser igual al Email para usuarios externos.");

            // Validación de FullName / LastName
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("El nombre completo es obligatorio para usuarios externos.");

            // Validación del PNetSystemId
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El PNetSystemId es obligatorio y debe ser mayor a cero.")
                .MustAsync(SystemExists).WithMessage(x => $"No se encontró un sistema con Id {x.PNetSystemId}");

            // Validación de perfiles (lista no vacía y cada uno debe existir en DB)
            RuleFor(x => x.Profiles)
                .NotEmpty().WithMessage("Debe asignar al menos un perfil.");

            RuleForEach(x => x.Profiles)
                .MustAsync(ProfileExists).WithMessage(id => $"El perfil con Id {id} no existe en la base de datos.");

            //Validación de que el perfil pertenezca al sistema asignado
            RuleForEach(x => x.Profiles)
                .MustAsync(async (command, profileId, cancellationToken) =>
                {
                    var perfil = await _perfilRepository.GetOneAsync(p => p.Id == profileId);

                    // Si no existe, ya lo controla la validación anterior (ProfileExists)
                    if (perfil == null) return true;

                    // Validamos que el perfil pertenezca al sistema indicado
                    return perfil.PNetSystemId == command.PNetSystemId;
                })
                .WithMessage((command, profileId) =>
                    $"El perfil con Id {profileId} no pertenece al sistema {command.PNetSystemId}.");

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
