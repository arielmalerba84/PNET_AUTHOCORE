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

        public DateTime? CreatedAt { get; init; } 
        public DateTime DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public int PNetSystemId { get; init; }

        // Lista de roles a asignar al crear el perfil
        public List<int> RoleIds { get; init; } = new();

    }

    public class CreatePerfilCommandHandler : IRequestHandler<CreateProfileCommand, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IProfileRoleRepository _profileRoleRepository;

        public CreatePerfilCommandHandler(
            IPerfilRepository perfilRepository,
            IProfileRoleRepository profileRoleRepository,
            IUnitOfWork unitOfWork,
            IDateTimeHelper dateTimeHelper)
        {
            _perfilRepository = perfilRepository;
            _profileRoleRepository = profileRoleRepository;
            _unitOfWork = unitOfWork;
            _dateTimeHelper = dateTimeHelper;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
        {
           
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                // Crear el perfil
                var perfilToAdd = command.Adapt<Perfil>();
                perfilToAdd.DateFrom = _dateTimeHelper.ToDateOnly(perfilToAdd.DateFrom);
                perfilToAdd.DateTo = _dateTimeHelper.ToDateOnly(perfilToAdd.DateTo);
                perfilToAdd.CreatedAt = DateTime.UtcNow.ToArgentinaTime();

                await _perfilRepository.AddAsync(perfilToAdd);
                

                // Crear los PerfilRol asociados
                foreach (var roleId in command.RoleIds.Distinct())
                {
                    var perfilRol = new PerfilRol
                    {
                        ProfileId = perfilToAdd.Id,
                        RoleId = roleId,
                        CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                        IsDeleted = false
                    };
                    await _profileRoleRepository.AddAsync(perfilRol);
                }

                await _unitOfWork.SaveChangesAsync();

                return ResultResponse<PerfilDto>.Ok(perfilToAdd.Adapt<PerfilDto>());

            }
            catch (Exception ex)
            {
                throw new CommandException("Error al Guardar los datos", ex);

            }
         
        }
    }
}
