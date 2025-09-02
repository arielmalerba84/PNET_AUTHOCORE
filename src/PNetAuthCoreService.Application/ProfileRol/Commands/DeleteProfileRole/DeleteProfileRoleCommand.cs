using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Application.Role.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands.DeleteProfileRole
{
    public class DeleteProfileRoleCommand : IRequest<ResultResponse<PerfilRolDto>>
    {
        public int ProfileId { get; set; }

        public int RoleId { get; set; }  
    }

    public class DeleteProfileRoleCommandHandler : IRequestHandler<DeleteProfileRoleCommand, ResultResponse<PerfilRolDto>> 
    {
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProfileRoleCommandHandler(IProfileRoleRepository profileRoleRepository, IUnitOfWork unitOfWork)
        {
            _profileRoleRepository = profileRoleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<PerfilRolDto>> Handle(DeleteProfileRoleCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var profileRoleToDelete = await _profileRoleRepository.GetOneAsync(pr => pr.ProfileId == command.ProfileId && pr.RoleId == command.RoleId);
               
                await _profileRoleRepository.DeleteAsync(profileRoleToDelete!);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return profileRoleToDelete.Adapt<PerfilRolDto>();

            }
            catch (Exception)
            {

                await _unitOfWork.RollbackAsync();
                throw;
            }

          

        }
    }
}
