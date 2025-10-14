using PNet.Framework.Aplication.Common.Models;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles
{
    public record GetAllWithSelectComboQuery : IRequest<IList<LookupDto>>
    {
        public int? ProfileId { get; init; }
        public int? PNetSystemId { get; init; }
      
       
    }

    public class GetAllWithSelectComboQueryHandler : IRequestHandler<GetAllWithSelectComboQuery, IList<LookupDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
      


        public GetAllWithSelectComboQueryHandler(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
            
        }

        public async Task<IList<LookupDto>> Handle(GetAllWithSelectComboQuery request, CancellationToken cancellationToken)
        {
          return await _perfilRepository.GetAllWithSelectAsync(request.PNetSystemId,request.ProfileId);
        }
    }
}
