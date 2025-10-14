using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserPNetSystems.Queries.GetAvailableProfilesForUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetProfilesByUserId
{
    public class GetProfilesByUserIdQueryValidator : AbstractValidator<GetProfilesByUserIdQuery>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPNetSystemRepository _pnetSystemRepository;

        public GetProfilesByUserIdQueryValidator(IUserRepository userRepository, IPNetSystemRepository pnetSystemRepository)
        {
            _userRepository = userRepository;
            _pnetSystemRepository = pnetSystemRepository;

            RuleFor(x => x.UserId)
                     .Cascade(CascadeMode.Stop)
                     .NotEmpty().WithMessage("El campo UserId es obligatorio")
                     .GreaterThan(0).WithMessage("El UserId debe ser mayor a cero")
                     .MustAsync(UserIdExistsAsync).WithMessage("El usuario no existe en nuestros registros.");

            RuleFor(x => x.PNetSystemId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo PNetSystemId es obligatorio")
                .GreaterThan(0).WithMessage("El PNetSystemId debe ser mayor a cero")
                .MustAsync(SystemIdExistsAsync).WithMessage("El sistema no existe en nuestros registros.");
        }

        private async Task<bool> UserIdExistsAsync(int userId, CancellationToken cancellationToken)
        {
            return await _userRepository.ExistsAsync(userId);
        }

        private async Task<bool> SystemIdExistsAsync(int systemId, CancellationToken cancellationToken)
        {
            return await _pnetSystemRepository.ExistsAsync(systemId);
        }
    }
}