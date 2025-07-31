using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Commands.CreateSystem
{
    public class CreateSystemCommandValidator : AbstractValidator<CreateSystemCommand>
    {
        public CreateSystemCommandValidator()
        {

          

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres");

            RuleFor(x => x.SystemXApiKey)
              .NotEmpty().WithMessage("El SystemXApiKey es obligatorio")
              .MaximumLength(500).WithMessage("El SystemXApiKey no debe tener mas de 500 caracteres");

            RuleFor(x => x.Description)
              .MaximumLength(100).WithMessage("Description no debe tener mas de 500 caracteres");

            RuleFor(x => x.SystemCode)
              .MaximumLength(100).WithMessage("El SystemCode no debe tener mas de 100 caracteres");

            RuleFor(x => x.IsEnabled)
             .NotNull().WithMessage("El estado es obligatorio")
             .Equal(true).WithMessage("El sistema debe estar habilitado");

            RuleFor(x => x.IsDeleted)
             .NotNull().WithMessage("El estado es obligatorio")
             .Equal(false).WithMessage("El sistema debe estar habilitado");


        }
    }
}
