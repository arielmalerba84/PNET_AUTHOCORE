using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {/*Formulario edición lateral o popup.            

IsEnabled      Habilitado (Sí/No)  

Email (si es externo) 

Perfiles 

El resto de los campos no se editarán, ya que no hay un método en el api de secman para la edición. */

        

        private readonly IUserRepository _userRepository;

        public UpdateUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;



            RuleFor(x => x.Email)
      .NotEmpty().WithMessage("El Email es obligatorio")
            .MaximumLength(100).WithMessage("El Email no debe tener mas de 150 caracteres")
          .MustAsync(async (command, Email, cancellation) =>
          {
              var existingUser = await _userRepository.GetOneAsync(r => r.Email.ToLower() == Email.ToLower());
              return existingUser == null;
          }).WithMessage("Ya existe un Usuario con ese Email.");



            //RuleFor(x => x.IsEnabled)
            //.NotNull().WithMessage("El estado es obligatorio");
           // .Equal(true).WithMessage("El sistema debe estar habilitado");

            RuleFor(x => x.IsDeleted)
             .NotNull().WithMessage("El estado es obligatorio");
             //.Equal(false).WithMessage("El sistema debe estar habilitado");




            //      RuleFor(x => x.Perfiles)
            //.NotEmpty().WithMessage("El nombre es obligatorio")

            //      .MaximumLength(100).WithMessage("El Perfiles no debe tener mas de 100 caracteres")

        }
    }
}
