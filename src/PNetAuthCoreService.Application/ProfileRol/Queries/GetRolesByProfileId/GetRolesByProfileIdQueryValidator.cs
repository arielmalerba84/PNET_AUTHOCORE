using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Queries.GetRolesByProfileId
{
    public class GetRolesByProfileIdQueryValidator : AbstractValidator<GetRolesByProfileIdQuery>    
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetRolesByProfileIdQueryValidator(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;

            RuleFor(x => x.ProfileId)
               .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage("El campo ID es obligatorio")
               .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
               .MustAsync(async (ProfileId, cancellation) => await PerfilExists(ProfileId))
               .WithMessage("El perfil seleccionado no existe en nuestros registros.");

        }

        private async Task<bool> PerfilExists(int ProfileId)
        {
            var rol = await _perfilRepository.GetByIdAsync(ProfileId);
            return rol != null;
        }

    }
}
