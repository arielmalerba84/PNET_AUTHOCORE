using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId
{
    public class GetAvaibleRolesByProfileIdQueryValidator : AbstractValidator<GetAvaibleRolesByProfileIdQuery>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IPnetSystemRepository _pnetSystemRepository;

        public GetAvaibleRolesByProfileIdQueryValidator(IPerfilRepository perfilRepository, IPnetSystemRepository pnetSystemRepository)
        {
            _perfilRepository = perfilRepository;
            _pnetSystemRepository = pnetSystemRepository;

            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo ID es obligatorio")
                .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
                .MustAsync(async (ProfileId, cancellation) => await PerfilExists(ProfileId))
                .WithMessage("El perfil seleccionado no existe en nuestros registros.");

            RuleFor(x => x.SystemId)
                 .Cascade(CascadeMode.Stop)
                 .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
                 .NotEmpty().WithMessage("El campo ID es obligatorio")
                 .MustAsync(async (SystemId, cancellation) => await SystemExists(SystemId))
                 .WithMessage("El sistema seleccionado no existe en nuestros registros.");

        }

        private async Task<bool> PerfilExists(int ProfileId)
        {
            var rol = await _perfilRepository.GetByIdAsync(ProfileId);
            return rol != null;
        }

        private async Task<bool> SystemExists(int SystemId)
        {
            var rol = await _pnetSystemRepository.GetByIdAsync(SystemId);
            return rol != null;
        }

    }
}
