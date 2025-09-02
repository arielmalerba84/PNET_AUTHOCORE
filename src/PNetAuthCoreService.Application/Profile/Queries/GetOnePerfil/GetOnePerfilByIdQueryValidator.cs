using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil
{
    public class GetOnePerfilByIdQueryValidator : AbstractValidator<GetOnePerfilById>
    {
        private readonly IPerfilRepository _perfilRepository;
       
        public GetOnePerfilByIdQueryValidator(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;

            RuleFor(x => x.Id)
                  .Cascade(CascadeMode.Stop)
                  .NotEmpty().WithMessage("El campo ID es obligatorio")
                  .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
                  .MustAsync(async (id, cancellation) => await PerfilExists(id))
                  .WithMessage("El perfil solicitado no existe en nuestros registros.");
        }

        private async Task<bool> PerfilExists(int id)
        {
            var rol = await _perfilRepository.GetByIdAsync(id);
            return rol != null;
        }
    }
}