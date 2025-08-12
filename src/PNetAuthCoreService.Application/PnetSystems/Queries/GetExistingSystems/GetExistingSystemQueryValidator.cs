using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetExistingSystems
{
    public class GetExistingSystemQueryValidator : AbstractValidator<GetExistingSystems>
    {

        private readonly IPnetSystemRepository _repo;
        public GetExistingSystemQueryValidator(IPnetSystemRepository repo)
        {

            _repo = repo;


            RuleFor(x => x.IsDeleted)
              .NotNull().WithMessage("El campo es obligatorio");
             
        }

       


    }
}
