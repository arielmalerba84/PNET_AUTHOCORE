using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.DeleteUser
{
    public  class DeleteUserCommand : IRequest<ResultResponse<UserDto>>
    {
        public int Id { get; set; }
        public int UserStatesId { get; set; }


     //   public DateTime? UpdatedAt { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

    }


    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, ResultResponse<UserDto>>
    {

        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {

            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultResponse<UserDto>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {

                var existingUser = await _userRepository.GetByIdAsync(request.Id);
                request.Adapt(existingUser);

                existingUser!.IsDeleted = true;
                existingUser.IsRoot = false;
                existingUser.UpdateAt = DateTime.UtcNow.ToArgentinaTime();
                existingUser.UserStatesId = request.UserStatesId;

                await _userRepository.UpdateAsync(existingUser);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return existingUser.Adapt<UserDto>();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
