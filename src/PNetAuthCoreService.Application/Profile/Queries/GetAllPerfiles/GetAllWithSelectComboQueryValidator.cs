using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles
{
    public class GetAllWithSelectComboQueryValidator : AbstractValidator<GetAllWithSelectComboQuery>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IPNetSystemRepository _pNetSystemRepository;

        public GetAllWithSelectComboQueryValidator(
            IPerfilRepository perfilRepository,
            IPNetSystemRepository pNetSystemRepository)
        {
            _perfilRepository = perfilRepository;
            _pNetSystemRepository = pNetSystemRepository;

            // ProfileId: opcional. Si viene, debe ser > 0 y existir en BD (no eliminado).
            RuleFor(x => x.ProfileId)
                .Cascade(CascadeMode.Stop)
                .Must(profileId => !profileId.HasValue || profileId.Value > 0)
                .WithMessage("ProfileId debe ser mayor que 0.")
                .MustAsync(async (profileId, ct) =>
                {
                    if (!profileId.HasValue) return true; // no viene => OK
                    var perfil = await _perfilRepository.GetByIdAsNoTrackingAsync(profileId.Value);
                    return perfil != null && !perfil.IsDeleted;
                })
                .WithMessage(x => $"El perfil {x.ProfileId} no existe o está eliminado.");

            // PNetSystemId: idem
            RuleFor(x => x.PNetSystemId)
                .Cascade(CascadeMode.Stop)
                .Must(systemId => !systemId.HasValue || systemId.Value > 0)
                .WithMessage("PNetSystemId debe ser mayor que 0.")
                .MustAsync(async (systemId, ct) =>
                {
                    if (!systemId.HasValue) return true;
                    var system = await _pNetSystemRepository.GetByIdAsync(systemId.Value);
                    return system != null && !system.IsDeleted;
                })
                .WithMessage(x => $"El sistema {x.PNetSystemId} no existe o está eliminado.");
        }
    }
}

