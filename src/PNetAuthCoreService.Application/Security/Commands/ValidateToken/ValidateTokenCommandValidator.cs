using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.ValidateToken
{
    public class ValidateTokenJWTCommandValidator : AbstractValidator<ValidateTokenCommand>
    {
        public ValidateTokenJWTCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty()
                .WithMessage("El token es obligatorio para validar.");
        }
    }
}