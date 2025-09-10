using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetByNameAsync
{
    public class GetByNameAsyncQueryValidator : AbstractValidator<GetByNameAsync>
    {
        private readonly IPNetSystemRepository _repo;
        public GetByNameAsyncQueryValidator(IPNetSystemRepository repo)


        {

            _repo = repo;

            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("El nombre es obligatorio")
               .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres");
        }



    }
}
