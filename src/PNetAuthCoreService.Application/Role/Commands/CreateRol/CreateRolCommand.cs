using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNet.Framework.Helpers.Utilities;

namespace PNetAuthCoreService.Application.Role.Commands.CreateRol
{
    public record CreateRolCommand : IRequest<ResultResponse<RolDto>>
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int PNetSystemId { get; init; }
        public string Code { get; set; } = string.Empty;    
        public DateTime DateFrom { get; init; } = DateTime.UtcNow.ToArgentinaTime();
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow.ToArgentinaTime();
        public DateTime? DateTo { get; init; } = null;
        public DateTime? UpdateAt { get; init; } = null;
        public bool IsEnabled { get; init; } = true;
        public bool IsDeleted { get; init; } = false;

    }

    public class CreateRolCommandHandler : IRequestHandler<CreateRolCommand, ResultResponse<RolDto>>
    {
        private readonly IRolRepository _RolRepository;
        private readonly IUnitOfWork _UnitOfWork;

        public CreateRolCommandHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _RolRepository = rolRepository;
            _UnitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<RolDto>> Handle(CreateRolCommand command, CancellationToken cancellationToken)
        {
              
            
                await _UnitOfWork.BeginTransactionAsync();

                try
                {
                    var rolToAdd = command.Adapt<Rol>();
                    await _RolRepository.AddAsync(rolToAdd);
                    await _UnitOfWork.SaveChangesAsync();
                    await _UnitOfWork.CommitAsync();
                    return rolToAdd.Adapt<RolDto>();
                //Esto si es necesario enviar a otras apis
                //rol.AddDomainEvent(new ProcessItemCreatedEvent(rol));

            }
                catch (Exception)
                {

                    await _UnitOfWork.RollbackAsync();
                    throw;
                }

                //return ResultResponse<RolDto>.Ok(rol.Adapt<RolDto>());
        }
    }
}
