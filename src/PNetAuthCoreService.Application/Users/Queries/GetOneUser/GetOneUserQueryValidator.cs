using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Queries.GetOneUser
{
    public class GetOneUserQueryValidator : AbstractValidator<GetOneUserQuery>
    {

        private readonly IUserRepository _repo;
        public GetOneUserQueryValidator(IUserRepository repo)


        {

            _repo = repo;

            RuleFor(x => x.UserId)
                  .NotEmpty().WithMessage("El campo ID es obligatorio")
                .MustAsync(ExistId).WithMessage(x => $"El usuario con ID {x.UserId} no existe");
        }


        private async Task<bool> ExistId(int UserId, CancellationToken token)
        {
            if (UserId <= 0) return false; 
            var result = await _repo.GetByIdAsync(UserId);
            return result != null;
        }
    }
}
