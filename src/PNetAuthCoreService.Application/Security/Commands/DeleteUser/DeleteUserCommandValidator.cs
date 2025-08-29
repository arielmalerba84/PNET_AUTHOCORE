using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.DeleteUser
{
  
        public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
        {
            public DeleteUserCommandValidator()
            {
                RuleFor(x => x.Email)
                    .NotEmpty()
                    .WithMessage("El email es obligatorio.")
                    .EmailAddress()
                    .WithMessage("El email no tiene un formato válido.");
            }
        }
    }