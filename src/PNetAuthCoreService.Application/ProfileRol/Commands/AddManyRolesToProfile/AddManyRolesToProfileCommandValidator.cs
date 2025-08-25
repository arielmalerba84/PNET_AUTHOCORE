using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Domain.Constants;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile
{
    public class AddManyRolesToProfileCommandValidator : AbstractValidator<AddManyRolesToProfileCommand>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IRolRepository _rolRepository;

        public AddManyRolesToProfileCommandValidator(IProfileRoleRepository profileRoleRepository, IRolRepository rolRepository, IPerfilRepository perfilRepository)
        {
            _profileRoleRepository = profileRoleRepository;
            _perfilRepository = perfilRepository;   
            _rolRepository = rolRepository; 

            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo ID es obligatorio")
                .GreaterThan(0).WithMessage("rofileId debe ser mayor que 0");

            RuleForEach( x => x.RoleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo ID es obligatorio")
                .GreaterThan(0).WithMessage("rofileId debe ser mayor que 0");

            // Evitar duplicados dentro del mismo request
            RuleFor(x => x.RoleId)
                .Must(list => list.Distinct().Count() == list.Count)
                .WithMessage("No se permiten RoleId duplicados dentro del mismo request.");

            // Evitar combinaciones existentes en la base de datos

            RuleForEach(x => x.RoleId)
                .MustAsync( async (command, roleId, cancellation) =>
                {
                    return !await _profileRoleRepository.ExistsAsync(command.ProfileId, roleId);
                })
                .WithMessage("La combinación ProfileId + RoleId ya existe en nuetros registros.");


            //  Evitar combinaciones ya existentes en la base
            RuleForEach(x => x.RoleId)
                .MustAsync(async (command, roleId, cancellation) =>
                {
                    return !await _profileRoleRepository.ExistsAsync(command.ProfileId, roleId);
                })
                .WithMessage("La combinación ProfileId + RoleId ya existe en nuestros registros.");

            // Validar existencia y vigencia de roles
            RuleFor(x => x)
                .MustAsync(async (command, cancellation) =>
                    await AreAllRolesValidAsync(command.RoleId))
                .WithMessage("Alguno de los roles no existe o está eliminado.");

            // Validar que todos los roles pertenezcan al mismo sistema que el perfil
            RuleFor(x => x)
                .MustAsync(EnsureRolesMatchProfileSystemAsync)
                .WithMessage("Todos los roles deben pertenecer al mismo sistema que el perfil.");
        }

        //  Verifica que el perfil exista y esté activo
        private async Task<Perfil?> GetValidProfileAsync(int profileId)
        {
            var perfil = await _perfilRepository.GetByIdAsNoTrackingAsync(profileId);
            return perfil?.IsDeleted == false ? perfil : null;
        }

        // Verifica que todos los roles existan y estén activos
        private async Task<bool> AreAllRolesValidAsync(List<int> roleIds)
        {
            var roles = await _rolRepository.GetByIdsAsync(roleIds);
            return roles.Count == roleIds.Count && roles.All(r => !r.IsDeleted);
        }

        //Verifica que todos los roles pertenezcan al mismo sistema que el perfil
        private async Task<bool> EnsureRolesMatchProfileSystemAsync(AddManyRolesToProfileCommand command, CancellationToken cancellationToken)
        {
            var perfil = await GetValidProfileAsync(command.ProfileId);
            if (perfil == null)
                return false;

            var roles = await _rolRepository.GetByIdsAsync(command.RoleId);
            return roles.All(r => r.PNetSystemId == perfil.PNetSystemId);
        }
    }
}