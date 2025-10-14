using Mapster;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.DeleteProfile
{
    public class DeleteProfileCommand : IRequest<ResultResponse<PerfilDto>>
    {
        public int Id { get; set; }
    }

    public class DeleteProfileCommandHandler : IRequestHandler<DeleteProfileCommand, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeHelper _dateTimeHelper;

        public DeleteProfileCommandHandler(IPerfilRepository perfilRepository, IProfileRoleRepository profileRoleRepository, IUnitOfWork unitOfWork, IDateTimeHelper dateTimeHelper)
        {
            _perfilRepository = perfilRepository;
            _profileRoleRepository = profileRoleRepository;
            _unitOfWork = unitOfWork;
            _dateTimeHelper = dateTimeHelper;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(DeleteProfileCommand command, CancellationToken cancellationToken)
        {
            try
            {
                // Obtener perfil
                var perfilToDelete = await _perfilRepository.GetOneAsync(x => x.Id == command.Id);
                
                // Actualizar DateTo antes del soft delete
                perfilToDelete!.DateTo =  _dateTimeHelper.ToDateOnly(DateTime.UtcNow.ToArgentinaTime());

                // Soft delete de todos los PerfilRol asociados
                var perfilroles = await _profileRoleRepository.GetAllByAsync(pr => pr.ProfileId == perfilToDelete.Id);
                foreach (var perfilRol in perfilroles)
                {
                    await _profileRoleRepository.DeleteAsync(perfilRol);
                }

                // Soft delete del perfil
                await _perfilRepository.DeleteAsync(perfilToDelete);

                // Guardar todo en una sola transacción
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return ResultResponse<PerfilDto>.Ok(perfilToDelete.Adapt<PerfilDto>());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new CommandException("Error al eliminar el perfil y sus roles.", ex);
            }
        }
    }
}