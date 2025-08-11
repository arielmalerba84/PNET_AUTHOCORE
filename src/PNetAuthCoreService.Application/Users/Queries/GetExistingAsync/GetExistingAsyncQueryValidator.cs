using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Queries.GetExistingAsync
{
    internal class GetExistingAsyncQueryValidator : AbstractValidator<GetExistingUser>
    {


        private readonly IUserRepository _repo;
        public GetExistingAsyncQueryValidator(IUserRepository repo)


        {

            _repo = repo;

            RuleFor(x => x.IsDeleted)

                .NotNull().WithMessage("El estado es obligatorio");
        }
    }
}
