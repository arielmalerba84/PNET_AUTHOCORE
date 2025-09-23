using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserPNetSystems.Queries.GetSystemsByUserId;

public class GetSystemsByUserIdQueryValidator : AbstractValidator<GetSystemsByUserIdQuery>
{
    private readonly IUserRepository _userRepository;

    public GetSystemsByUserIdQueryValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;

        RuleFor(x => x.UserId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El campo UserId es obligatorio")
            .GreaterThan(0).WithMessage("El UserId debe ser mayor a cero")
            .MustAsync(UserIdExistsAsync).WithMessage("El usuario no existe en nuestros registros.");
    }

    private async Task<bool> UserIdExistsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _userRepository.ExistsAsync(userId); 
    }
}
