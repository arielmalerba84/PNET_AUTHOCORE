using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Commands.DeleteSystem
{
    public class DeleteSystemCommand : IRequest<ResultResponse<int>>
    {
        [Required]

        public int SystemId { get; set; }
        
        public bool IsDeleted { get; set; } = false;
    }

    public class DeleteSystemCommandHandler : IRequestHandler<DeleteSystemCommand, ResultResponse<int>>
    {
        private readonly IPnetSystemRepository _pnetRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSystemCommandHandler(IPnetSystemRepository repository, IUnitOfWork unit)
        {
            _pnetRepository = repository;
            _unitOfWork = unit;
        }

        public async Task<ResultResponse<int>> Handle(DeleteSystemCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingSystem = await _pnetRepository.GetByIdAsync(request.SystemId);

                if (existingSystem == null)
                {
                    throw new KeyNotFoundException($"Sistema con ID {request.SystemId} no encontrado.");
                }

                // Actualizar propiedades

                existingSystem!.IsDeleted = request.IsDeleted;
                existingSystem.UpdateAt = DateTime.UtcNow;

                await _pnetRepository.UpdateAsync(existingSystem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return existingSystem.SystemId;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }


}
