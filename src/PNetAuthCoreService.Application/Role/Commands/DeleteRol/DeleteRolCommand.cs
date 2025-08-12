using Mapster;
using Microsoft.AspNetCore.Diagnostics;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Commands.DeleteRol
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

        public async Task<ResultResponse<RolDto>> Handle(DeleteRolCommand command, CancellationToken cancellationToken)
        {
            //1 buscar el rol
          var rolDBtoDelete = await  _rolRepository.GetOneAsync( x => x.RoleId == command.RolId);

            //rolDBtoDelete!.IsEnabled = false;
            rolDBtoDelete!.DateTo = DateTime.UtcNow;
            await _rolRepository.DeleteAsync(rolDBtoDelete!);

            return rolDBtoDelete.Adapt<RolDto>();

        }
    }
}
