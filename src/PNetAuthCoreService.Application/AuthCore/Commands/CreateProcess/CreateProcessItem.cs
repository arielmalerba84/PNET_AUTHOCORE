using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Domain.Events;
using System.ComponentModel.DataAnnotations;

namespace PNetAuthCoreService.Application.AuthCore.Commands.CreateProcess
{
    public class CreateProcessItemCommand : IRequest<ResultResponse<int>>
    {
        [Required]
        public int Id { get; init; }

    }

    public class CreateProcessItemCommandHandler : IRequestHandler<CreateProcessItemCommand, ResultResponse<int>>
    {
        private readonly IProcessItemRepository _processItemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProcessItemCommandHandler(IProcessItemRepository processItemRepository, IUnitOfWork _unitOfWork)
        {
            _processItemRepository = processItemRepository;
            this._unitOfWork = _unitOfWork;
        }

        public Task<ResultResponse<int>> Handle(CreateProcessItemCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //public Task<ResultResponse<int>> Handle(CreateProcessItemCommand request, CancellationToken cancellationToken)
        //{
        //    var entity = new ProcessItem
        //    {
        //        Id = request.Id,
        //        Done = false
        //    };

        //    //public async Task<ResultResponse<int>> Handle(CreateProcessItemCommand request, CancellationToken cancellationToken)
        //    //{
        //    //    //var entity = new ProcessItem
        //    //    //{
        //    //    //    Id = request.Id,
        //    //    //    Done = false
        //    //    //};

        //    //    //await _unitOfWork.BeginTransactionAsync();
        //    //    //try
        //    //    //{
        //    //    //    await _processItemRepository.AddAsync(entity);
        //    //    //    await _unitOfWork.SaveChangesAsync();
        //    //    //    await _unitOfWork.CommitAsync();

        //    //    //    //Esto si es necesario enviar a otras apis
        //    //    //    entity.AddDomainEvent(new ProcessItemCreatedEvent(entity));

        //    //    return entity.Id;
        //    //    //}
        //    //    //catch
        //    //    //{
        //    //    //    await _unitOfWork.RollbackAsync();
        //    //    //    throw;
        //    //    //}


        //}
    }
}
