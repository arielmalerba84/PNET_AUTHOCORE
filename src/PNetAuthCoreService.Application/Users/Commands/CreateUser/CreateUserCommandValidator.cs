using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        

        private readonly IUserRepository _userRepository;

        public CreateUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.UserName)
         .NotEmpty().WithMessage("El nombre es obligatorio.")
               .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres.")
             .MustAsync(async (command, name, cancellation) =>
             {
                 var existingUser = await _userRepository.GetOneAsync(r => r.UserName.ToLower() == name.ToLower());
                 return existingUser == null;
             }).WithMessage("Ya existe un Usuario con ese nombre.");

            RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El Email es obligatorio.")
            .EmailAddress().WithMessage("El formato del email no es válido.")
            .MaximumLength(150).WithMessage("El Email no debe tener mas de 150 caracteres")
              .MustAsync(async (command, Email, cancellation) =>
              {
                  var existingUser = await _userRepository.GetOneAsync(r => r.Email.ToLower() == Email.ToLower());
                  return existingUser == null;
              }).WithMessage("Ya existe un Usuario con ese Email.");

            RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("El FullName es obligatorio.")
            .MaximumLength(250).WithMessage("El FullName no debe tener mas de 250 caracteres.");



            RuleFor(x => x.IsInternal)
            .NotNull().WithMessage("El campo IsInternal es obligatorio.")
            .Must(value => value == true || value == false)
            .WithMessage("El campo IsInternal debe ser un valor booleano válido (true o false).");

        }
    }
}
