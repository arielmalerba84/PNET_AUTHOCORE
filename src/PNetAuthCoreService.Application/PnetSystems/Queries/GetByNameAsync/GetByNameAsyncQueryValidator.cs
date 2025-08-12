using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetByNameAsync
{
    public class GetByNameAsyncQueryValidator : AbstractValidator<GetByNameAsync>
    {
        private readonly IPnetSystemRepository _repo;
        public GetByNameAsyncQueryValidator(IPnetSystemRepository repo)


        {

            _repo = repo;

            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("El nombre es obligatorio")
               .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres");
        }



    }
}
