using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Queries.GetByNameAsync
{
    public class GetByNameAsyncQueryValidator : AbstractValidator<GetByNameUser>
    {
        private readonly IUserRepository _repo;
        public GetByNameAsyncQueryValidator(IUserRepository repo)


        {

            _repo = repo;

            RuleFor(x => x.UserName)
             //  .NotEmpty().WithMessage("El nombre es obligatorio")
               .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres");

            RuleFor(x => x.PageNumber)
              .GreaterThanOrEqualTo(1).WithMessage("PageNumber debe ser mayor o igual a uno.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize debe ser mayor o igual a uno.");
        }

    }
}
