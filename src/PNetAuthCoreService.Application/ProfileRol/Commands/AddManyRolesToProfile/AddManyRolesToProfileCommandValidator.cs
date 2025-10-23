using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile
{
    public class AddManyRolesToProfileCommandValidator : AbstractValidator<AddManyRolesToProfileCommand>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IRolRepository _rolRepository;

        // Inyectamos los repositorios necesarios para validar datos existentes en la base.
        public AddManyRolesToProfileCommandValidator(
            IProfileRoleRepository profileRoleRepository,
            IRolRepository rolRepository,
            IPerfilRepository perfilRepository)
        {
            _profileRoleRepository = profileRoleRepository;
            _perfilRepository = perfilRepository;
            _rolRepository = rolRepository;

            // --- VALIDACIÓN 1: ID de perfil obligatorio y válido ---
            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop) // Si falla una regla, detiene la validación de las siguientes
                .NotEmpty().WithMessage("El campo ProfileId es obligatorio.")
                .GreaterThan(0).WithMessage("ProfileId debe ser mayor que 0.");

            // --- VALIDACIÓN 2: Cada ID de rol debe ser válido individualmente ---
            RuleForEach(x => x.RoleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo RoleId es obligatorio.")
                .GreaterThan(0).WithMessage("RoleId debe ser mayor que 0.");

            // --- VALIDACIÓN 3: La lista de roles no puede estar vacía ni tener duplicados ---
            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("La lista de roles no puede estar vacía.")
                .Must(list => list.Distinct().Count() == list.Count)
                .WithMessage("No se permiten RoleId duplicados dentro del mismo request.");

            // --- VALIDACIÓN 4: Validaciones personalizadas asíncronas ---
            RuleForEach(x => x.RoleId)
                .CustomAsync(async (roleId, context, cancellation) =>
                {
                    // Obtenemos el comando completo para acceder al ProfileId
                    var command = context.InstanceToValidate;

                    // OPCIONAL: Verificar si ya existe la combinación (perfil + rol)
                    //var exists = await _profileRoleRepository.ExistsAsync(command.ProfileId, roleId);
                    //if (exists)
                    //    context.AddFailure($"La combinación ProfileId + RoleId ({roleId}) ya existe.");

                    // --- Validar que el rol exista y no esté eliminado ---
                    var rol = await _rolRepository.GetByIdAsync(roleId);
                    if (rol == null || rol.IsDeleted)
                        context.AddFailure($"El rol {roleId} no existe o está eliminado.");

                    // --- Validar que el perfil exista y no esté eliminado ---
                    var perfil = await _perfilRepository.GetByIdAsNoTrackingAsync(command.ProfileId);
                    if (perfil == null || perfil.IsDeleted)
                        context.AddFailure("ProfileId", $"El perfil {command.ProfileId} no existe o está eliminado.");

                    // --- Validar que el rol pertenezca al mismo sistema del perfil ---
                    else if (rol != null && rol.PNetSystemId != perfil.PNetSystemId)
                        context.AddFailure($"El rol {roleId} no pertenece al sistema del perfil.");
                });
        }
    }
}
