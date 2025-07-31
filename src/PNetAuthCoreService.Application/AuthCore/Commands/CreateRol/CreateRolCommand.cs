using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Commands.CreateRol
{
    public record CreateRolCommand : IRequest<ResultResponse<RolDto>>
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int SystemId { get; init; }
        public DateTime DateFrom { get; init; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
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

        public async Task<ResultResponse<RolDto>> Handle(CreateRolCommand request, CancellationToken cancellationToken)
        {
                Rol rol =new();
            
                await _UnitOfWork.BeginTransactionAsync();

                try
                {
                    rol = request.Adapt<Rol>();
                    await _RolRepository.AddAsync(rol);
                    await _UnitOfWork.SaveChangesAsync();
                    await _UnitOfWork.CommitAsync();

                    //Esto si es necesario enviar a otras apis
                    //rol.AddDomainEvent(new ProcessItemCreatedEvent(rol));

            }
                catch (Exception)
                {

                    await _UnitOfWork.RollbackAsync();
                    throw;
                }

                return rol.Adapt<RolDto>();
                //return ResultResponse<RolDto>.Ok(rol.Adapt<RolDto>());

            
        }
    }
}
