using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Queries.SecmanUsers
{
    public class GetSecmanUsersQueryValidator : AbstractValidator<GetSecmanUsersQuery>
    {

        private readonly IPNetSystemRepository _pnetrepository;

        public GetSecmanUsersQueryValidator(IPNetSystemRepository pnetrepository)
        {
            _pnetrepository = pnetrepository;

            RuleFor(x => x.PNetSystemId)
                .NotEmpty().WithMessage("El campo ID es obligatorio")
                .GreaterThan(0).WithMessage("Id debe ser mayor a 0")
                .MustAsync(ExistId).WithMessage(x => $"El sistema con ID {x.PNetSystemId} no existe en nuestros registros");
        }

        private async Task<bool> ExistId(int PNetSystemId, CancellationToken token)
        {
            if (PNetSystemId <= 0) return false; // Filtra valores inválidos antes de consultar la BD
            var result = await _pnetrepository.GetByIdAsync(PNetSystemId);
            return result != null;
        }
    }
}
