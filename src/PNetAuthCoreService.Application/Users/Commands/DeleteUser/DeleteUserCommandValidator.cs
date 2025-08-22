using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.DeleteUser
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {


        private readonly IUserRepository _userRepository;

        public DeleteUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.Id)
        .NotEmpty().WithMessage("El campo ID es obligatorio")
       .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
       .MustAsync(async (id, cancellation) => await UserExist(id))
       .WithMessage("No existe Usuario con ese ID");


           


        }

        private async Task<bool> UserExist(int id)
        {
            var rol = await _userRepository.GetByIdAsync(id);
            return rol != null;


        }
    }
}
