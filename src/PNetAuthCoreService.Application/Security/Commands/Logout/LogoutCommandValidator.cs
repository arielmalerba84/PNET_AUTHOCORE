using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Logout
{
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            // Token: obligatorio
            RuleFor(x => x.Token)
                .NotEmpty()
                .WithMessage("El token es obligatorio para cerrar sesión.");
        }
    }
}