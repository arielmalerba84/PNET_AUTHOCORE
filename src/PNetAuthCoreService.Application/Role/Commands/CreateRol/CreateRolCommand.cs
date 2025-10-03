using Mapster;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Events;
using PNetAuthCoreService.Domain.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Commands.CreateRol
{
    public record CreateRolCommand : IRequest<ResultResponse<RolDto>>
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int PNetSystemId { get; init; }
        public string Code { get; set; } = string.Empty;    
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow.ToArgentinaTime();    
        public DateTime DateFrom { get; init; } = DateTime.UtcNow.ToArgentinaTime();
        public DateTime? DateTo { get; init; } = null;

    }

    public class CreateRolCommandHandler : IRequestHandler<CreateRolCommand, ResultResponse<RolDto>>
    {
        private readonly IRolRepository _RolRepository;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IDateTimeHelper _dateHelper;

        public CreateRolCommandHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork, IDateTimeHelper dateHelper)
        {
            _RolRepository = rolRepository;
            _UnitOfWork = unitOfWork;
            _dateHelper = dateHelper;
        }

        public async Task<ResultResponse<RolDto>> Handle(CreateRolCommand command, CancellationToken cancellationToken)
        {

                try
                {
                    var rolToAdd = command.Adapt<Rol>();

               
                    // Convertimos DateTime a DateOnly
                    rolToAdd.DateFrom = _dateHelper.ToDateOnly(command.DateFrom);
                    rolToAdd.DateTo = _dateHelper.ToDateOnly(command.DateTo);


                    await _RolRepository.AddAsync(rolToAdd);
                        await _UnitOfWork.SaveChangesAsync();

                        return rolToAdd.Adapt<RolDto>();
              

            }
                catch (Exception ex)
                {
                throw new CommandException("Error al Guardar los datos", ex);
            }

            
        }
    }
}
