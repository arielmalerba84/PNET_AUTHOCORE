using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.DeleteProfile
{
    public class DeleteProfileCommandValidator : AbstractValidator<DeleteProfileCommand>
    {
        private readonly IPerfilRepository _perfilRepository;

        public DeleteProfileCommandValidator(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;

           RuleFor(x => x.ProfileId)
          .Cascade(CascadeMode.Stop)
          .NotEmpty().WithMessage("El campo ID es obligatorio")
          .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
          .MustAsync(async (id, cancellation) => await ProfileExists(id))
          .WithMessage("El perfil no existe en nuetros registros.");
        }

        private async Task<bool> ProfileExists(int id)
        {
            var rol = await _perfilRepository.GetByIdAsync(id);
            return rol != null;
        }
    }
}
