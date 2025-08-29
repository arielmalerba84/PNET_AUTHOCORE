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

        public AddManyRolesToProfileCommandValidator(
            IProfileRoleRepository profileRoleRepository,
            IRolRepository rolRepository,
            IPerfilRepository perfilRepository)
        {
            _profileRoleRepository = profileRoleRepository;
            _perfilRepository = perfilRepository;
            _rolRepository = rolRepository;

            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo ProfileId es obligatorio.")
                .GreaterThan(0).WithMessage("ProfileId debe ser mayor que 0.");

            RuleForEach(x => x.RoleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo RoleId es obligatorio.")
                .GreaterThan(0).WithMessage("RoleId debe ser mayor que 0.");

            RuleFor(x => x.RoleId)
                .Must(list => list.Distinct().Count() == list.Count)
                .WithMessage("No se permiten RoleId duplicados dentro del mismo request.");

            // CAMBIO CLAVE: usamos CustomAsync en RuleForEach para asociar errores directamente a cada RoleId
            RuleForEach(x => x.RoleId)
                .CustomAsync(async (roleId, context, cancellation) =>
                {
                    var command = context.InstanceToValidate;

                    var exists = await _profileRoleRepository.ExistsAsync(command.ProfileId, roleId);
                    if (exists)
                        context.AddFailure($"La combinación ProfileId + RoleId ({roleId}) ya existe.");

                    var rol = await _rolRepository.GetByIdAsync(roleId);
                    if (rol == null || rol.IsDeleted)
                        context.AddFailure($"El rol {roleId} no existe o está eliminado.");

                    var perfil = await _perfilRepository.GetByIdAsNoTrackingAsync(command.ProfileId);
                    if (perfil == null || perfil.IsDeleted)
                        context.AddFailure("ProfileId", $"El perfil {command.ProfileId} no existe o está eliminado.");
                    else if (rol != null && rol.PNetSystemId != perfil.PNetSystemId)
                        context.AddFailure($"El rol {roleId} no pertenece al sistema del perfil.");
                });
        }
    }
}
