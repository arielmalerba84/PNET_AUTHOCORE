using FluentValidation;
using PNetAuthCoreService.Application.Security.Commands;
using System.Linq;
using System.Text.RegularExpressions;

namespace PNetAuthCoreService.Application.Security.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            // EMAIL: validación según si es interno o externo
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.");

            When(x => x.IsInternal, () =>
            {
                RuleFor(x => x.Email)
                    .Matches(@"^[^@]+@provinciaNet\.com\.ar$")
                    .WithMessage("El correo de usuario interno debe ser @provinciaNet.com.ar");
            });

            // NOMBRE COMPLETO
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre completo no puede exceder los 100 caracteres.");

            // PASSWORD: solo requerido para externos
            When(x => !x.IsInternal, () =>
            {
                RuleFor(x => x.Password)
                    .NotEmpty().WithMessage("La contraseña es obligatoria para usuarios externos.")
                    .MinimumLength(10).WithMessage("La contraseña debe tener al menos 10 caracteres.")
                    .Must(ContainLowerCase).WithMessage("La contraseña debe contener al menos 1 letra minúscula.")
                    .Must(ContainUpperCase).WithMessage("La contraseña debe contener al menos 1 letra mayúscula.")
                    .Must(ContainNumber).WithMessage("La contraseña debe contener al menos 1 número.")
                    .Must(p => CountSpecialCharacters(p) >= 2).WithMessage("La contraseña debe contener al menos 2 caracteres especiales.");
            });

            // status_id: siempre 2
            RuleFor(x => x.StatusId)
                .Equal(2).WithMessage("El estado debe ser 2 (Activo).");

            // organization_id: siempre 1
            RuleFor(x => x.OrganizationId)
                .Equal(1).WithMessage("La organización debe ser 1 (ProvinciaNet).");

            // comment: opcional, máximo 255
            RuleFor(x => x.Comment)
                .MaximumLength(255).WithMessage("El comentario no puede exceder los 255 caracteres.");

            // send_password_by_email: obligatorio
            RuleFor(x => x.SendPasswordByEmail)
                .NotNull().WithMessage("El campo send_password_by_email es obligatorio.");

            // is_internal: obligatorio
            RuleFor(x => x.IsInternal)
                .NotNull().WithMessage("El campo is_internal es obligatorio.");

            // roles: al menos uno
            RuleFor(x => x.Roles)
                .NotEmpty().WithMessage("Debe asignar al menos un rol al usuario.");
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
