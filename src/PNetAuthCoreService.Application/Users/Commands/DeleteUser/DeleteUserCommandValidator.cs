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

            RuleFor(x => x.UserId)
        .NotEmpty().WithMessage("El campo ID es obligatorio")
       .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
       .MustAsync(async (id, cancellation) => await UserExist(id))
       .WithMessage("No existe Usuario con ese ID");


            //RuleFor(x => x.IsEnabled)
            //.NotNull().WithMessage("El estado es obligatorio")
            //.Equal(false).WithMessage("El usuario no debe estar habilitado");

            //RuleFor(x => x.IsDeleted)
            // .NotNull().WithMessage("El estado es obligatorio")
            // .Equal(true).WithMessage("El usuario debe estar habilitado");




            //      RuleFor(x => x.Perfiles)
            //.NotEmpty().WithMessage("El nombre es obligatorio")
            //      .MaximumLength(100).WithMessage("El Perfiles no debe tener mas de 100 caracteres")



        }

        private async Task<bool> UserExist(int id)
        {
            var rol = await _userRepository.GetByIdAsync(id);
            return rol != null;


        }
    }
}
