using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using PNetAuthCoreService.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace PNetAuthCoreService.Application.PNetSystems.Commands.UpdateSystem
{
    public class UpdateSystemCommand : IRequest<ResultResponse<PNetSystemsDto>>
    {
        [Required]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SystemXApiKey { get; set; } = string.Empty;
        public string? SystemCode { get; set; }
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;
       // public bool IsDeleted { get; set; } = false;
    }

    public class UpdateSystemCommandHandler : IRequestHandler<UpdateSystemCommand, ResultResponse<PNetSystemsDto>>
    {
        private readonly IPNetSystemRepository _pnetRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSystemCommandHandler(IPNetSystemRepository repository, IUnitOfWork unit)
        {
            _pnetRepository = repository;
            _unitOfWork = unit;
        }

        public async Task<ResultResponse<PNetSystemsDto>> Handle(UpdateSystemCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingSystem = await _pnetRepository.GetByIdAsync(request.Id);

                existingSystem!.Name = request.Name;
                existingSystem!.Description = request.Description;  
                existingSystem!.UpdateAt = DateTime.UtcNow.ToArgentinaTime();
                existingSystem!.SystemXApiKey = request.SystemXApiKey;
                existingSystem!.SystemCode = request.SystemCode ?? string.Empty;
                existingSystem.IsEnabled = request.IsEnabled;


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