using Mapster;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.DeleteProfile
{
    public class DeleteProfileCommand : IRequest<ResultResponse<PerfilDto>>
    {
        public int Id { get; set; }
    }

    public class DeleteProfileCommandHandler : IRequestHandler<DeleteProfileCommand, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProfileCommandHandler(IPerfilRepository perfilRepository, IUnitOfWork unitOfWork)
        {
            _perfilRepository = perfilRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(DeleteProfileCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var perfilToDelete = await _perfilRepository.GetOneAsync(x => x.Id == command.Id);

                //perfilToDelete!.IsEnabled = false;
                perfilToDelete!.DateTo = DateTime.UtcNow.ToArgentinaTime();
                await _perfilRepository.DeleteAsync(perfilToDelete!);
                await _unitOfWork.SaveChangesAsync();
                return perfilToDelete.Adapt<PerfilDto>();

            }
            catch (Exception ex)
            {

                throw new CommandException("Error al Guardar los datos", ex);
            }

   
        }
    }
}
