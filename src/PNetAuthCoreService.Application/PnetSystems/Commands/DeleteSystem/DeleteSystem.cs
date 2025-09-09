using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Commands.DeleteSystem
{
    public class DeleteSystemCommand : IRequest<ResultResponse<PNetSystemsDto>>
    {
        [Required]

        public int SystemId { get; set; }
        
        public bool IsDeleted { get; set; } = false;

        public bool IsEnabled { get; set; }
    }

    public class DeleteSystemCommandHandler : IRequestHandler<DeleteSystemCommand, ResultResponse<PNetSystemsDto>>
    {
        private readonly IPNetSystemRepository _pnetRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSystemCommandHandler(IPNetSystemRepository repository, IUnitOfWork unit)
        {
            _pnetRepository = repository;
            _unitOfWork = unit;
        }

        public async Task<ResultResponse<PNetSystemsDto>> Handle(DeleteSystemCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingSystem = await _pnetRepository.GetByIdAsync(request.SystemId);


                // Actualizar propiedades

                existingSystem!.IsDeleted = request.IsDeleted;
                existingSystem.UpdateAt = DateTime.UtcNow;
                existingSystem!.IsEnabled = request.IsDeleted;

                await _pnetRepository.UpdateAsync(existingSystem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return existingSystem.Adapt<PNetSystemsDto>();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }


}
