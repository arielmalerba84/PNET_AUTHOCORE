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
                .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres")
                 .MustAsync(async (dto, name, cancellation) => await ExistsNameAsync(dto.Id, name))
                    .WithMessage("Ya existe el Nombre en el sistema");


            RuleFor(x => x.SystemXApiKey)
              .NotEmpty().WithMessage("El SystemXApiKey es obligatorio")
              .MaximumLength(256).WithMessage("El SystemXApiKey no debe tener mas de 256 caracteres")
              .MustAsync(async (dto, systemXApiKey, cancellation) => await ExistsApiKeyAsync(dto.Id, systemXApiKey))
                    .WithMessage("Ya existe la API-Key en el sistema");

            RuleFor(x => x.Description)
              .MaximumLength(500).WithMessage("Description no debe tener mas de 500 caracteres");

            RuleFor(x => x.SystemCode)
               .NotEmpty().WithMessage("El SystemCode es obligatorio")
              .MaximumLength(100).WithMessage("El SystemCode no debe tener mas de 100 caracteres")
              .MustAsync(async (dto, code, cancellation) => await ExistsCodeAsync(dto.Id, code))
                    .WithMessage("Ya existe el Código en el sistema");

            RuleFor(x => x.IsEnabled)
             .NotNull().WithMessage("El estado es obligatorio");

            

        }

        private async Task<bool> SystemExist(int id)
        {
            var rol = await _repo.GetByIdAsync(id);
            return rol != null;


        }
        private async Task<bool> ExistsNameAsync(int id, string code)
        {
            return !await _repo.ExistsUpdateNameAsync(id, code);

        }


        private async Task<bool> ExistsCodeAsync(int id, string code)
        {
            return !await _repo.ExistsUpdateCodeAsync(id,code);

        }

        private async Task<bool> ExistsApiKeyAsync(int id, string key)
        {
            return !await _repo.ExistsUpdateApiKeyAsync(id,key);

        }
    }
}
