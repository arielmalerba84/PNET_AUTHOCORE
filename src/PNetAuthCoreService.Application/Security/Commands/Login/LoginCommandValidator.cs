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
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                 .MinimumLength(10).WithMessage("La contraseña debe tener al menos 10 caracteres.")
                    .Must(ContainLowerCase).WithMessage("La contraseña debe contener al menos 1 letra minúscula.")
                    .Must(ContainUpperCase).WithMessage("La contraseña debe contener al menos 1 letra mayúscula.")
                    .Must(ContainNumber).WithMessage("La contraseña debe contener al menos 1 número.")
                    .Must(p => CountSpecialCharacters(p) >= 2).WithMessage("La contraseña debe contener al menos 2 caracteres especiales.");

            // APP NAME: opcional, pero si se requiere, por ejemplo longitud máxima
            RuleFor(x => x.app_name)
                 .NotEmpty().WithMessage("El appname es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre de la aplicación no puede exceder los 50 caracteres.");
        }
        private bool ContainLowerCase(string password) =>
           password.Any(char.IsLower);

        private bool ContainUpperCase(string password) =>
            password.Any(char.IsUpper);

        private bool ContainNumber(string password) =>
            password.Any(char.IsDigit);

        private static int CountSpecialCharacters(string input) =>
            Regex.Matches(input, @"[^a-zA-Z0-9]").Count;
    }
}
