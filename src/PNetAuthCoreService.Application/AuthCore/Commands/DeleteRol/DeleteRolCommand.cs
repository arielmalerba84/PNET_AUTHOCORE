using Mapster;
using Microsoft.AspNetCore.Diagnostics;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Commands.DeleteRol
{
    public record DeleteRolCommand : IRequest<ResultResponse<RolDto>>
    {
        public int RolId { get; set; }
    }

    
    public class DeleteRolCommandHandler : IRequestHandler<DeleteRolCommand, ResultResponse<RolDto>>
    {
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRolCommandHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<RolDto>> Handle(DeleteRolCommand request, CancellationToken cancellationToken)
        {
            //1 buscar el rol
          var rolDB = await  _rolRepository.GetOneAsync( x => x.RoleId == request.RolId);

            if (rolDB == null) {

               return ResultResponse<RolDto>.Failure
                      (new Error(ErrorCodeResponse.NotFound, $"rol no  encontrado con el id {request.RolId}"));

            }
           
                rolDB!.IsDeleted = true;
                rolDB!.IsEnabled = false;
                await _unitOfWork.BeginTransactionAsync();
                await _rolRepository.UpdateAsync(rolDB);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
           
            return rolDB.Adapt<RolDto>();

        }
    }
}
