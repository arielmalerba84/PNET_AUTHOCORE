using Mapster;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.CreateProfile
{
    public record CreateProfileCommand : IRequest<ResultResponse<PerfilDto>>
    {
        
        public string Name { get; init; } = string.Empty;

        public string? Description { get; init; }

        public string ProfileCode {  get; init; }   = string.Empty ;

        public DateTime? CreatedAt { get; init; } = DateTime.UtcNow.ToArgentinaTime();
        public DateTime DateFrom { get; init; }
        public DateTime? DateTo { get; init; }

        public int PNetSystemId { get; init; }

    }

    public class CreatePerfilCommandHandler : IRequestHandler<CreateProfileCommand, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeHelper _dateTimeHelper;

        public CreatePerfilCommandHandler(IPerfilRepository perfilRepository, IUnitOfWork unitOfWork, IDateTimeHelper dateTimeHelper)
        {
            _perfilRepository = perfilRepository;
            _unitOfWork = unitOfWork;
            _dateTimeHelper = dateTimeHelper;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
        {

            try
            {
  
                var perfilToAdd = command.Adapt<Perfil>();

                // Normalizamos solo fecha
                perfilToAdd.DateFrom = _dateTimeHelper.ToDateOnly(perfilToAdd.DateFrom);
                perfilToAdd.DateTo = _dateTimeHelper.ToDateOnly(perfilToAdd.DateTo);
                
                await _perfilRepository.AddAsync(perfilToAdd);
                await _unitOfWork.SaveChangesAsync();
      

                return perfilToAdd.Adapt<PerfilDto>();

            }
            catch (Exception ex)
            {
                throw new CommandException("Error al Guardar los datos", ex);

            }
         
        }
    }
}
