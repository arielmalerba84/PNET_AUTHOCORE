using Ardalis.GuardClauses;
using Mapster;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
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

        public string ProfileCode { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; } 
        public DateTime? DateTo { get; set; }  
        public int PNetSystemId { get; set; } 
        
    }

    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, ResultResponse<PerfilDto>> 
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeHelper _dateTimeHelper;

        public UpdateProfileCommandHandler(IPerfilRepository perfilRepository, IUnitOfWork unitOfWork, IDateTimeHelper dateTimeHelper)
        {
            _perfilRepository = perfilRepository;
            _unitOfWork = unitOfWork;
            _dateTimeHelper = dateTimeHelper;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
        {
            
               var perfilDb = await _perfilRepository.GetOneAsync( x => x.Id == command.Id );

              

                perfilDb!.Name = command.Name;
                perfilDb.Description = command.Description;
                // Normalizamos solo fecha
                perfilDb.DateFrom = _dateTimeHelper.ToDateOnly(command.DateFrom);
            perfilDb.DateTo = _dateTimeHelper.ToDateOnly(command.DateTo);
            perfilDb.ProfileCode = command.ProfileCode;
            perfilDb.PNetSystemId = command.PNetSystemId; 
                perfilDb.UpdateAt = DateTime.UtcNow.ToArgentinaTime();


                await _perfilRepository.UpdateAsync(perfilDb!);
                await _unitOfWork.SaveChangesAsync();


                return perfilDb.Adapt<PerfilDto>();
       
         

         
        }
    }
}
