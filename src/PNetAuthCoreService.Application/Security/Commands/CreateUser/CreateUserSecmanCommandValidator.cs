using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands;
using System.Linq;
using System.Text.RegularExpressions;

namespace PNetAuthCoreService.Application.Security.Commands.CreateUser
{
    public class CreateUserSecmanCommandValidator : AbstractValidator<CreateUserSecmanCommand>
    {
        public CreateUserSecmanCommandValidator(ISecmanApiClient secmanApiClient)
        {
            var policies = secmanApiClient.GetPolicies().Result.Data;

            RuleFor(x => x.email)
                .NotEmpty().WithMessage("El email es obligatorio.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.");

            When(x => x.is_internal, () =>
            {
                RuleFor(x => x.email)
                    .Matches(@"^[^@]+@provinciaNet\.com\.ar$")
                    .WithMessage("El correo de usuario interno debe ser @provinciaNet.com.ar");
            });

            RuleFor(x => x.fullname)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre completo no puede exceder los 100 caracteres.");

            When(x => !x.is_internal, () =>
            {
                RuleFor(x => x.password)
                    .NotEmpty().WithMessage("La contraseña es obligatoria para usuarios externos.")
                    .MinimumLength(policies.minimal_length_password).WithMessage($"La contraseña debe tener al menos {policies.minimal_length_password} caracteres.")
                    .Must(p => CountChar(p, char.IsLower) >= policies.cant_minimal_letter).WithMessage($"Debe contener al menos {policies.cant_minimal_letter} letra(s) minúscula(s).")
                    .Must(p => CountChar(p, char.IsUpper) >= policies.cant_minimal_capital_letter).WithMessage($"Debe contener al menos {policies.cant_minimal_capital_letter} letra(s) mayúscula(s).")
                    .Must(p => CountChar(p, char.IsDigit) >= policies.cant_minimal_number).WithMessage($"Debe contener al menos {policies.cant_minimal_number} número(s).")
                    .Must(p => CountSpecialCharacters(p) >= policies.count_special_character).WithMessage($"Debe contener al menos {policies.count_special_character} caracter(es) especial(es).");
            });

            RuleFor(x => x.status_id)
                .Equal(2).WithMessage("El estado debe ser 2 (Activo).");

            RuleFor(x => x.organization_id)
                .Equal(1).WithMessage("La organización debe ser 1 (ProvinciaNet).");

            RuleFor(x => x.comment)
                .MaximumLength(255).WithMessage("El comentario no puede exceder los 255 caracteres.");

            RuleFor(x => x.sendPasswordByEmail)
                .NotNull().WithMessage("El campo send_password_by_email es obligatorio.");

            RuleFor(x => x.is_internal)
                .NotNull().WithMessage("El campo is_internal es obligatorio.");

            RuleFor(x => x.roles)
                .NotEmpty().WithMessage("Debe asignar al menos un rol al usuario.");
        }

        private static int CountChar(string input, Func<char, bool> predicate) =>
            input.Count(predicate);

        private static int CountSpecialCharacters(string input) =>
            Regex.Matches(input, @"[^a-zA-Z0-9]").Count;
    }

}
