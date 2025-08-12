using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using PNetAuthCoreService.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem
{
    public class UpdateSystemCommand : IRequest<ResultResponse<PnetSystemsDto>>
    {
        [Required]
        public int SystemId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        //public string SystemXApiKey { get; set; } = string.Empty;
        //public string? SystemCode { get; set; }
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;
       // public bool IsDeleted { get; set; } = false;
    }

    public class UpdateSystemCommandHandler : IRequestHandler<UpdateSystemCommand, ResultResponse<PnetSystemsDto>>
    {
        private readonly IPnetSystemRepository _pnetRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSystemCommandHandler(IPnetSystemRepository repository, IUnitOfWork unit)
        {
            _pnetRepository = repository;
            _unitOfWork = unit;
        }

        public async Task<ResultResponse<PnetSystemsDto>> Handle(UpdateSystemCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingSystem = await _pnetRepository.GetByIdAsync(request.SystemId);

                //if (existingSystem == null)
                //{
                //    throw new KeyNotFoundException($"Sistema con ID {request.SystemId} no encontrado.");
                //}

                // Actualizar propiedades
                // Actualizar solo propiedades proporcionadas
                //if (request.Name != null)
                  

                //if (request.Description != null)
                    existingSystem!.Description = request.Description;

               // if (request.SystemXApiKey != null)
             

               // if (request.SystemCode != null)
                   

                existingSystem!.UpdateAt = DateTime.Now;
                existingSystem.IsEnabled = request.IsEnabled;
              //  existingSystem.IsDeleted = request.IsDeleted;

                await _pnetRepository.UpdateAsync(existingSystem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return existingSystem.Adapt<PnetSystemsDto>();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}