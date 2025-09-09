using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetOneSystem
{
    public class GetOneSystemQueryValidator : AbstractValidator<GetOneSystem>
    {
        private readonly IPNetSystemRepository _pnetrepository;


        public GetOneSystemQueryValidator(IPNetSystemRepository repository)
        {
            _pnetrepository = repository;

            RuleFor(x => x.SystemId)
                .NotEmpty().WithMessage("El campo ID es obligatorio")
                .GreaterThan(0).WithMessage("Id debe ser mayor a 0")
                .MustAsync(ExistId).WithMessage(x => $"El proceso con ID {x.SystemId} no existe");


        }

       

        private async Task<bool> ExistId(int SystemId,  CancellationToken token)
        {
            if (SystemId <= 0) return false; // Filtra valores inválidos antes de consultar la BD
            var result = await _pnetrepository.GetByIdAsync(SystemId);
            return result!= null;
        }
    }
}
