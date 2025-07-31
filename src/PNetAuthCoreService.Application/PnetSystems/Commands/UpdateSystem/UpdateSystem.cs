using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem
{
    public class UpdateSystemCommand : IRequest<ResultResponse<int>>
    {
        [Required]
        public int SystemId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SystemXApiKey { get; set; } = string.Empty;
        public string? SystemCode { get; set; }
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }

    public class UpdateSystemCommandHandler : IRequestHandler<UpdateSystemCommand, ResultResponse<int>>
    {
        private readonly IPnetSystemRepository _pnetRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSystemCommandHandler(IPnetSystemRepository repository, IUnitOfWork unit)
        {
            _pnetRepository = repository;
            _unitOfWork = unit;
        }

        public async Task<ResultResponse<int>> Handle(UpdateSystemCommand request, CancellationToken cancellationToken)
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
                existingSystem.Name = request.Name;
                existingSystem.Description = request.Description;
                existingSystem.SystemXApiKey = request.SystemXApiKey;
                existingSystem.SystemCode = request.SystemCode;
                existingSystem.UpdateAt = request.UpdateAt ?? DateTime.UtcNow;
                existingSystem.IsEnabled = request.IsEnabled;
                existingSystem.IsDeleted = request.IsDeleted;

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