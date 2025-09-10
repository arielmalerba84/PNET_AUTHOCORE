using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetEnabledSystems
{
  
    public class GetEnabledSystemQueryValidator : AbstractValidator<GetEnabledSystems>
    {
        private readonly IPNetSystemRepository _pnetrepository;


        public GetEnabledSystemQueryValidator(IPNetSystemRepository repository)
        {
            _pnetrepository = repository;

            RuleFor(x => x.IsEnabled)
                .NotNull().WithMessage("El estado es obligatorio");        
               



        }


       
    }
}
