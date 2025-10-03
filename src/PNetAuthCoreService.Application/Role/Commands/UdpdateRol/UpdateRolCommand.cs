using Mapster;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Commands.UdpdateRol
{
    public class UpdateRolCommand : IRequest<ResultResponse<RolDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        //public DateTime DateFrom { get; set; } 
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PNetSystemId { get; init; }
     

    }
    public class UpdateRolCommandHandler : IRequestHandler<UpdateRolCommand, ResultResponse<RolDto>>
    {
        private readonly IRolRepository _RolRepository;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IDateTimeHelper _dateHelper;

        public UpdateRolCommandHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork, IDateTimeHelper dateHelper)
        {
            _RolRepository = rolRepository;
            _UnitOfWork = unitOfWork;
            _dateHelper = dateHelper;
        }

        public async Task<ResultResponse<RolDto>> Handle(UpdateRolCommand command, CancellationToken cancellationToken)
        {

            try
            {

                var roldb = await _RolRepository.GetOneAsync(x => x.Id == command.Id);


                // Mapear propiedades simples
                command.Adapt(roldb);

                // Convertimos DateTime a DateOnly
                if (command.DateFrom.HasValue)
                    roldb!.DateFrom = _dateHelper.ToDateOnly(command.DateFrom.Value);

                if (command.DateTo.HasValue)
                    roldb!.DateTo = _dateHelper.ToDateOnly(command.DateTo.Value);

                // Fecha de última modificación
                roldb!.UpdateAt = DateTime.UtcNow.ToArgentinaTime();

                await _UnitOfWork.BeginTransactionAsync();
                await _RolRepository.UpdateAsync(roldb);
                await _UnitOfWork.SaveChangesAsync();

                return roldb.Adapt<RolDto>();

            }
            catch (Exception ex)
            {
                throw new CommandException("Error al Guardar los datos", ex);
            }

          
        }
    }
}
