using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Events;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PNetAuthCoreService.Application.PnetSystems.Commands.CreateSystem
{
    public class CreateSystemCommand : IRequest<ResultResponse<int>>
    {
   

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SystemXApiKey { get; set; } = string.Empty;
        public string SystemCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow.ToArgentinaTime();
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
    }

    public class CreateSystemCommandHandler : IRequestHandler<CreateSystemCommand, ResultResponse<int>>
    {


        private readonly IPnetSystemRepository _pnetrepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateSystemCommandHandler(IPnetSystemRepository repository, IUnitOfWork unit)
        { 
         _pnetrepository = repository;
            this._unitOfWork = unit;
        
        }


        public async Task<ResultResponse<int>> Handle(CreateSystemCommand request, CancellationToken cancellationToken)
        {
            var entity = new PnetSystem
            {
                Name = request.Name,
                Description = request.Description,
                SystemXApiKey = request.SystemXApiKey,
                SystemCode = request.SystemCode,
                CreatedAt = DateTime.Now,
                UpdateAt = null,
                IsEnabled = request.IsEnabled,
                IsDeleted = request.IsDeleted



            };

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _pnetrepository.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();


                //
                // entity.AddDomainEvent(new)
                entity!.AddDomainEvent(new PnetSystemCreatedEvent(entity));
                return entity.Id;

            }
            catch (Exception)
            {

                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
