using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetEnabledSystems
{
  
    public class GetEnabledSystemQueryValidator : AbstractValidator<GetEnabledSystems>
    {
        private readonly IPnetSystemRepository _pnetrepository;


        public GetEnabledSystemQueryValidator(IPnetSystemRepository repository)
        {
            _pnetrepository = repository;

            RuleFor(x => x.IsEnabled)
                .NotNull().WithMessage("El estado es obligatorio")        
                .Equal(true).WithMessage("El sistema debe estar habilitado");



        }


       
    }
}
