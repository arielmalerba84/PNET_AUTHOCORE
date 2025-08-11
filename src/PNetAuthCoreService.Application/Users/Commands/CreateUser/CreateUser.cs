using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<ResultResponse<UserDto>>
    {/*Inicio del registro BE 

CreatedAt (default fecha actual) 

UpdateAt (default null) 

IsEnabled  (default true) 

IsDeleted (default false) 
        
      No se puede duplicar username o email. 

Se graba en AuditLogs. 

El estado inicial debe ser válido. 


        IsDeleted vs IsDeleteable
      
      */


        public string UserName { get; set; } = string.Empty;//100

        public string Email { get; set; } = string.Empty;//150
        public string FullName { get; set; } = string.Empty;//250

        public string? Perfiles { get; set; } = string.Empty;//500
        public bool IsInternal { get; set; }

        public int UserStatesId { get; set; }

       // public DateTime CreatedAt { get; set; } = DateTime.Now;
      //  public DateTime? UpdatedAt { get; set; }
      //  public bool IsEnabled { get; set; } = true;
      //  public bool IsDeleted { get; set; } = false;

    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ResultResponse<UserDto>>
        {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {

            _userRepository = userRepository;
            _unitOfWork = unitOfWork;   
        }


        public async Task<ResultResponse<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var entity = new User
            {
                UserName = request.UserName,
                FullName = request.FullName,
                Email = request.Email,
                CreatedAt = DateTime.Now,
                UpdatedAt = null,
                IsEnabled = true,
                IsDeleted = false,
                IsInternal=request.IsInternal,
                UserStatesId = request.UserStatesId,
                Perfiles = request.Perfiles
                // 

            };

            await _unitOfWork.BeginTransactionAsync();
            try
            {

                await _userRepository.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return entity.Adapt<UserDto>();

            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
