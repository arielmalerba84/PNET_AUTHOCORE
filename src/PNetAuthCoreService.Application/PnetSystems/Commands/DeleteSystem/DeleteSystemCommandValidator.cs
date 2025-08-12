using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Commands.DeleteSystem
{
    public class DeleteSystemCommandValidator : AbstractValidator<DeleteSystemCommand>
    {
        private readonly IPnetSystemRepository _repo;

        public DeleteSystemCommandValidator(IPnetSystemRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.SystemId)
         .NotEmpty().WithMessage("El campo ID es obligatorio")
        .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
        .MustAsync(async (id, cancellation) => await SystemExist(id))
        .WithMessage("No existe sistema con ese ID");
   
        
        }

        private async Task<bool> SystemExist(int id)
        {
            var rol = await _repo.GetByIdAsync(id);
            return rol != null;


        }


    }
}
