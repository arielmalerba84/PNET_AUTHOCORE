using System;
using FluentValidation;
using System.Collections.Generic;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetFilteredList
{
    public class GetFilteredListQueryValidator : AbstractValidator<GetFilteredList>
    {
        private readonly IPnetSystemRepository _repo;
        public GetFilteredListQueryValidator(IPnetSystemRepository repo)


        {

            _repo = repo;

            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("El nombre es obligatorio")
               .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres");

            RuleFor(x => x.PageNumber)
              .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize at least greater than or equal to 1.");
        }


    }
}
