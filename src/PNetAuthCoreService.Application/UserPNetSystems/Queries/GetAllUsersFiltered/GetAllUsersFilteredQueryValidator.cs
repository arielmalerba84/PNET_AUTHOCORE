using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetAllUsersFiltered
{
    public class GetAllUsersFilteredQueryValidator : AbstractValidator<GetAllUsersFilteredQuery>
    {
        public GetAllUsersFilteredQueryValidator(
            IUserRepository userRepository,
            IPerfilRepository perfilRepository,
            IPNetSystemRepository pNetSystemRepository,
            IUserStatesRepository userStateRepository)
        {
            // UserId: si viene, debe existir y no estar eliminado
            RuleFor(x => x.UserId)
                .Cascade(CascadeMode.Stop)
                .Must(id => !id.HasValue || id.Value > 0)
                .WithMessage("UserId debe ser mayor que 0.")
                .MustAsync(async (id, ct) =>
                {
                    if (!id.HasValue) return true;
                    var user = await userRepository.GetByIdAsync(id.Value);
                    return user != null && !user.IsDeleted;
                })
                .WithMessage(x => $"El usuario {x.UserId} no existe o está eliminado.");

            // PNetSystemId: si viene, debe ser válido y activo
            RuleFor(x => x.PNetSystemId)
                .Cascade(CascadeMode.Stop)
                .Must(id => !id.HasValue || id.Value > 0)
                .WithMessage("PNetSystemId debe ser mayor que 0.")
                .MustAsync(async (id, ct) =>
                {
                    if (!id.HasValue) return true;
                    var system = await pNetSystemRepository.GetByIdAsync(id.Value);
                    return system != null && !system.IsDeleted;
                })
                .WithMessage(x => $"El sistema {x.PNetSystemId} no existe o está eliminado.");

            // ProfileId: si viene, debe existir y no estar eliminado
            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop)
                .Must(id => !id.HasValue || id.Value > 0)
                .WithMessage("ProfileId debe ser mayor que 0.")
                .MustAsync(async (id, ct) =>
                {
                    if (!id.HasValue) return true;
                    var perfil = await perfilRepository.GetByIdAsNoTrackingAsync(id.Value);
                    return perfil != null && !perfil.IsDeleted;
                })
                .WithMessage(x => $"El perfil {x.ProfileId} no existe o está eliminado.");

            // UserStateId: si viene, debe existir y estar activo
            RuleFor(x => x.UserStateId)
                .Cascade(CascadeMode.Stop)
                .Must(id => !id.HasValue || id.Value > 0)
                .WithMessage("UserStateId debe ser mayor que 0.")
                .MustAsync(async (id, ct) =>
                {
                    if (!id.HasValue) return true;
                    var state = await userStateRepository.GetByIdAsync(id.Value);
                    return state != null && !state.IsDeleted;
                })
                .WithMessage(x => $"El estado de usuario {x.UserStateId} no existe o está eliminado.");

            // Search: opcional, pero con longitud razonable
            RuleFor(x => x.Search)
                .MaximumLength(100)
                .WithMessage("El parámetro Search no puede superar los 100 caracteres.");

            // Paginación: obligatoria y con límites
            RuleFor(x => x.PageNumber)
                .NotEmpty().WithMessage("PageNumber es obligatorio.")
                .GreaterThan(0).WithMessage("PageNumber debe ser mayor que 0.");

            RuleFor(x => x.PageSize)
                .NotEmpty().WithMessage("PageSize es obligatorio.")
                .GreaterThan(0).WithMessage("PageSize debe ser mayor que 0.")
                .LessThanOrEqualTo(100).WithMessage("PageSize no puede ser mayor a 100.");
        }
    }
}
