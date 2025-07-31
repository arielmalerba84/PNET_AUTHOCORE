using Mapster;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Commands.UdpdateRol
{
    public class UpdateRolCommand : IRequest<ResultResponse<RolDto>>
    {
        public int RolId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DateFrom { get; set; } // NUEVO
        public DateTime? DateTo { get; set; }  // NUEVO
        public int SystemId { get; set; } // NUEVO
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; } = DateTime.UtcNow;
        public bool IsEnabled { get; set; }
        public bool IsDeleted { get; set; }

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

        public async Task<ResultResponse<RolDto>> Handle(UpdateRolCommand request, CancellationToken cancellationToken)
        {

            try
            {
                // 1. Buscar el rol
                var roldb = await _RolRepository.GetOneAsync(x => x.RoleId == request.RolId);

                // 3. Mapear los campos editables desde el request
                roldb!.Name = request.Name;
                roldb.Description = request.Description;
                roldb.DateFrom = request.DateFrom;// NUEVO
                roldb.DateTo = request.DateTo;// NUEVO
                roldb.SystemId = request.SystemId; // NUEVO
                roldb.IsEnabled = request.IsEnabled;
                roldb.IsDeleted = request.IsDeleted;
                roldb.UpdateAt = DateTime.UtcNow;


                await _UnitOfWork.BeginTransactionAsync();
                await _RolRepository.UpdateAsync(roldb);
                await _UnitOfWork.SaveChangesAsync();
                await _UnitOfWork.CommitAsync();

                return roldb.Adapt<RolDto>();
                //return ResultResponse<RolDto>.Ok(roldb.Adapt<RolDto>());
            }
            catch (Exception)
            {

                await _UnitOfWork.RollbackAsync();
                throw;
            }

          
        }
    }
}
