using Mapster;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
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
        public DateTime? DateTo { get; set; }
        public int PNetSystemId { get; init; }
        //public int SystemId { get; set; } 
        //public DateTime CreatedAt { get; set; }
        // public DateTime? UpdateAt { get; set; } = DateTime.UtcNow;
        //public bool IsEnabled { get; set; }
        // public bool IsDeleted { get; set; }

    }
    public class UpdateRolCommandHandler : IRequestHandler<UpdateRolCommand, ResultResponse<RolDto>>
    {
        private readonly IRolRepository _RolRepository;
        private readonly IUnitOfWork _UnitOfWork;

        public UpdateRolCommandHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _RolRepository = rolRepository;
            _UnitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<RolDto>> Handle(UpdateRolCommand command, CancellationToken cancellationToken)
        {

            try
            {

                var roldb = await _RolRepository.GetOneAsync(x => x.Id == command.Id);


                command.Adapt(roldb);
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
