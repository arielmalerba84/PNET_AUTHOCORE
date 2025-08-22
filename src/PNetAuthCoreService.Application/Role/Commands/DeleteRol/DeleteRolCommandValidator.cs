using PNetAuthCoreService.Application.Role.Commands.DeleteRol;
using PNetAuthCoreService.Application.Interfaces.Repositories;

public class DeleteRolCommandValidator : AbstractValidator<DeleteRolCommand>
{
    private readonly IRolRepository _rolRepository;

    public DeleteRolCommandValidator(IRolRepository rolRepository)
    {
        _rolRepository = rolRepository;

        RuleFor(x => x.RolId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El campo ID es obligatorio")
            .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
            .MustAsync(async (id, cancellation) => await RolExists(id))
            .WithMessage("El rol no existe.");
    }

    private async Task<bool> RolExists(int id)
    {
        var rol = await _rolRepository.GetByIdAsync(id);
        return rol != null;
    }
}
