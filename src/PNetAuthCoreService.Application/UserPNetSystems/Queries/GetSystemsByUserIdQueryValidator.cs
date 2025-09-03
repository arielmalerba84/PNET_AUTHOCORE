using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries
{
    public class GetSystemsByUserIdQueryValidator : AbstractValidator<GetSystemsByUserIdQuery>  
    {
        private readonly IPnetSystemRepository _PnetSystemRepository;

        public GetSystemsByUserIdQueryValidator(IPnetSystemRepository pnetSystemRepository)
        {
            _PnetSystemRepository = pnetSystemRepository;

            RuleFor( x => x.UserId )
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo UserId es obligatorio")
                .GreaterThan(0).WithMessage("El UserId debe ser mayor a cero")
                .MustAsync(UserIdExistsAsync)
                .WithMessage("El usuario no existe en nuestros registros.");


        }

        private async Task<bool> UserIdExistsAsync(int userId, CancellationToken cancellationToken) 
        {
          return await  _PnetSystemRepository.ExistsAsync(userId);
        }   
    }
}
