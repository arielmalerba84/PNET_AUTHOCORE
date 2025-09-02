using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.CreateProfile
{
    public record CreateProfileCommand : IRequest<ResultResponse<PerfilDto>>
    {
        
        public string Name { get; init; } = string.Empty;

        public string? Description { get; init; }

        public DateTime DateFrom { get; init; }
        public DateTime? DateTo { get; init; }

        public int PNetSystemId { get; init; }
        public DateTime CreatedAt { get; init; }

        public DateTime? UpdateAt { get; init; }

        public bool IsEnabled { get; init; }

        public bool IsDeleted { get; init; }
    }

    public class CreatePerfilCommandHandler : IRequestHandler<CreateProfileCommand, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePerfilCommandHandler(IPerfilRepository perfilRepository, IUnitOfWork unitOfWork)
        {
            _perfilRepository = perfilRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var perfilToAdd = command.Adapt<Perfil>();
                await _perfilRepository.AddAsync(perfilToAdd);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return perfilToAdd.Adapt<PerfilDto>();

            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
                
            }
         
        }
    }
}
