using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands
{
    public class AddManyRolesToProfileCommandValidator : AbstractValidator<AddManyRolesToProfileCommand>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;

        public AddManyRolesToProfileCommandValidator(IProfileRoleRepository profileRoleRepository)
        {
            _profileRoleRepository = profileRoleRepository;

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
        }

        
    }
}
