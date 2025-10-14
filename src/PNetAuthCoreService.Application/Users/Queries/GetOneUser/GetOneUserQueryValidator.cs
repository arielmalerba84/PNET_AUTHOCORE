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

            RuleFor(x => x.Id)
                  .NotEmpty().WithMessage("El campo ID es obligatorio.")
                 .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
                .MustAsync(ExistId).WithMessage(x => $"El usuario con ID {x.Id} no existe.");
        }


        private async Task<bool> ExistId(int Id, CancellationToken token)
        {
            if (Id <= 0) return false; 
            var result = await _repo.GetByIdAsync(Id);
            return result != null;
        }
    }
}
