using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            // EMAIL: obligatorio y formato válido
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.");

            // PASSWORD: obligatorio
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.");
                 

            // APP NAME: opcional, pero si se requiere, por ejemplo longitud máxima
            RuleFor(x => x.app_name)
                 .NotEmpty().WithMessage("El appname es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre de la aplicación no puede exceder los 50 caracteres.");
        }
       
    }
}
