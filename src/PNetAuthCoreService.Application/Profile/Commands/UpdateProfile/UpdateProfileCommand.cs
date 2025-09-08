using Ardalis.GuardClauses;
using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.UpdateProfile
{
    public record class UpdateProfileCommand :  IRequest<ResultResponse<PerfilDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DateFrom { get; set; } 
        public DateTime? DateTo { get; set; }  
        public int PNetSystemId { get; set; } 
        
       // public DateTime CreatedAt { get; set; }
        //public DateTime? UpdateAt { get; set; } = DateTime.UtcNow;
       // public bool IsEnabled { get; set; }
       // public bool IsDeleted { get; set; }
    }

    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, ResultResponse<PerfilDto>> 
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProfileCommandHandler(IPerfilRepository perfilRepository, IUnitOfWork unitOfWork)
        {
            _perfilRepository = perfilRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
               var perfilDb = await _perfilRepository.GetOneAsync( x => x.Id == command.Id );

                if(perfilDb == null)
                    throw new CommandException($"Perfil con Id {command.Id} no encontrado");

                perfilDb.Name = command.Name;
                perfilDb.Description = command.Description;
                perfilDb.DateFrom = command.DateFrom;
                perfilDb.DateTo = command.DateTo;
                perfilDb.PNetSystemId = command.PNetSystemId; 
                perfilDb.UpdateAt = DateTime.UtcNow.ToArgentinaTime();


                await _perfilRepository.UpdateAsync(perfilDb!);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return perfilDb.Adapt<PerfilDto>();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new CommandException("Error al Guardar los datos", ex);
            }

         
        }
    }
}
