using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Commands.UpdateSystem
{
    public class UpdateSystemCommandValidator : AbstractValidator<UpdateSystemCommand>
    {
        private readonly IPNetSystemRepository _repo;

        public UpdateSystemCommandValidator(IPNetSystemRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El campo ID es obligatorio")
            .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
            .MustAsync(async (id, cancellation) => await SystemExist(id))
            .WithMessage("No existe sistema con ese ID");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres");

            RuleFor(x => x.SystemXApiKey)
              .NotEmpty().WithMessage("El SystemXApiKey es obligatorio")
              .MaximumLength(256).WithMessage("El SystemXApiKey no debe tener mas de 256 caracteres");

            RuleFor(x => x.Description)
              .MaximumLength(500).WithMessage("Description no debe tener mas de 500 caracteres");

            RuleFor(x => x.SystemCode)
               .NotEmpty().WithMessage("El SystemCode es obligatorio")
              .MaximumLength(10).WithMessage("El SystemCode no debe tener mas de 10 caracteres");

            RuleFor(x => x.IsEnabled)
             .NotNull().WithMessage("El estado es obligatorio");

          


        }

        private async Task<bool> SystemExist(int id)
        {
            var rol = await _repo.GetByIdAsync(id);
            return rol != null;


        }
    }
}
