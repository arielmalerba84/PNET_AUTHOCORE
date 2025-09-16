using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Commands.CreateSystem
{
    public class CreateSystemCommandValidator : AbstractValidator<CreateSystemCommand>
    {

        private readonly IPNetSystemRepository _repo;
        public CreateSystemCommandValidator(IPNetSystemRepository repo)
        {

            _repo = repo;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres")
                .MustAsync(async (command, name, cancellation) =>
                {
                    var existingSystem = await _repo.GetOneAsync(p => p.Name.ToLower() == name.ToLower());
                    return existingSystem == null;

                })
                .WithMessage("Ya existe Sistema con ese nombre");

            RuleFor(x => x.SystemXApiKey)
              .NotEmpty().WithMessage("El SystemXApiKey es obligatorio")
              .MaximumLength(256).WithMessage("El SystemXApiKey no debe tener mas de 256 caracteres")
              .MustAsync(async (SystemXApiKey, cancellation) => await ExistsApiKeyAsync(SystemXApiKey))
                            .WithMessage("Ya existe SystemXApiKey en el sitema");


            RuleFor(x => x.CreatedAt)
               .Cascade(CascadeMode.Stop)
               .Must(date => date != default(DateTime)) // No puede ser la fecha por defecto 01/01/0001
                   .WithMessage("El campo CreatedAt es obligatorio y no puede ser la fecha por defecto.");
              

            RuleFor(x => x.Description)
              .MaximumLength(500).WithMessage("Description no debe tener mas de 500 caracteres");

            RuleFor(x => x.SystemCode)
               .NotEmpty().WithMessage("El SystemCode es obligatorio")
               .MaximumLength(100).WithMessage("El SystemCode no debe tener mas de 100 caracteres")
               .MustAsync(async (SystemCode, cancellation) => await ExistsCodeAsync(SystemCode))
                            .WithMessage("Ya existe código en el sistema");

            RuleFor(x => x.IsEnabled)
             .NotNull().WithMessage("El estado es obligatorio")
             .Equal(true).WithMessage("El sistema debe estar habilitado");

            RuleFor(x => x.IsDeleted)
             .NotNull().WithMessage("El estado es obligatorio")
             .Equal(false).WithMessage("El sistema debe estar habilitado");


        }

        private async Task<bool> ExistsCodeAsync(string code)
        {
            return !await _repo.ExistsCodeAsync(code);

        }

        private async Task<bool> ExistsApiKeyAsync(string key)
        {
            return !await _repo.ExistsApiKeyAsync(key);

        }

    }
}
