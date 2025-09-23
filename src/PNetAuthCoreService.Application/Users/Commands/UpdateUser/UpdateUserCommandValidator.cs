using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        

        private readonly IUserRepository _userRepository;

        public UpdateUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;



            //RuleFor(x => x.Email)
            //.NotEmpty().WithMessage("El Email es obligatorio")
            //.EmailAddress().WithMessage("El formato del email no es válido.")
            //.MaximumLength(100).WithMessage("El Email no debe tener mas de 150 caracteres")
            //  .MustAsync(async (command, Email, cancellation) =>
            //  {
            //      var existingUser = await _userRepository.GetOneAsync(r => r.Email.ToLower() == Email.ToLower());
            //      return existingUser == null;
            //  }).WithMessage("Ya existe un Usuario con ese Email.");




            RuleFor(x => x.IsDeleted)
             .NotNull().WithMessage("El estado es obligatorio");
           




          

        }
    }
}
