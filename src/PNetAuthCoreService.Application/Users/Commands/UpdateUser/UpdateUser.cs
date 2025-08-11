using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<ResultResponse<UserDto>>
    {
        
         [Key]
        public int UserId { get; set; }

        public string Email { get; set; } = string.Empty;
        

        public string? Perfiles { get; set; } = string.Empty;
    

        public int UserStatesId { get; set; }

      
        //public DateTime? UpdatedAt { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }


    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ResultResponse<UserDto>>
    {

        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {

            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultResponse<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();
                try
            {
                var existingUser = await _userRepository.GetByIdAsync(request.UserId);
                request.Adapt(existingUser);
                existingUser!.UpdatedAt = DateTime.Now;
                existingUser.Email = request.Email;
                existingUser.Perfiles = request.Perfiles;
                existingUser.UserStatesId = request.UserStatesId;
                existingUser.IsDeleted= request.IsDeleted;
                existingUser.IsEnabled = request.IsEnabled;


                await _userRepository.UpdateAsync(existingUser);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return ResultResponse<UserDto>.Ok(existingUser.Adapt<UserDto>());

            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
