using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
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
        //public string SystemXApiKey { get; set; } = string.Empty;
        public string SystemCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
    }

    public class CreateSystemCommandHandler : IRequestHandler<CreateSystemCommand, ResultResponse<int>>
    {


        private readonly IPnetSystemRepository _pnetrepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IApiKeyService _apiKeyService;
        private readonly ILogger<CreateSystemCommandHandler> _logger;

        public CreateSystemCommandHandler(IPnetSystemRepository repository, IUnitOfWork unit, IApiKeyService apiKeyService,
            ILogger<CreateSystemCommandHandler> logger)
        { 
         _pnetrepository = repository;
            _unitOfWork = unit;
            _apiKeyService = apiKeyService;
            _logger = logger;

        }


        public async Task<ResultResponse<int>> Handle(CreateSystemCommand request, CancellationToken cancellationToken)
        {


            var apiKey = _apiKeyService.GenerateFixedApiKey();
            var hashedApiKey = _apiKeyService.HashApiKey(apiKey);


            var entity = new PnetSystem
            {
                Name = request.Name,
                Description = request.Description,
                SystemXApiKey = hashedApiKey,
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
            catch (Exception ex)
            {

                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "Error al crear el sistema: {SystemCode}", request.SystemCode);
                throw;
            }
        }
    }
}
