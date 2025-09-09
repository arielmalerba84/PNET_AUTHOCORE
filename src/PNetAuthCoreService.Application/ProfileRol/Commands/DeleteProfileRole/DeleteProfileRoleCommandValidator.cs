using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands.DeleteProfileRole
{
    public class DeleteProfileRoleCommandValidator : AbstractValidator<DeleteProfileRoleCommand>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;

        public DeleteProfileRoleCommandValidator(IProfileRoleRepository profileRoleRepository)
        {
            _profileRoleRepository = profileRoleRepository;

            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo ProfileId es obligatorio.")
                .GreaterThan(0).WithMessage("ProfileId debe ser mayor que 0.");

            RuleFor(x => x.RoleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo RoleId es obligatorio.")
                .GreaterThan(0).WithMessage("RoleId debe ser mayor que 0.");

            // Validación de combinación ProfileId + RoleId
            RuleFor(x => x)
                .MustAsync(async (command, cancellation) =>
                    await ProfileRoleExists(command.ProfileId, command.RoleId))
                .WithMessage("La combinación ProfileId + RoleId no existe en nuestros registros.");
        }

        private async Task<bool> ProfileRoleExists(int profileId, int roleId)
        {
            return await _profileRoleRepository.ExistsAsync(profileId, roleId);
        }
    }
}
