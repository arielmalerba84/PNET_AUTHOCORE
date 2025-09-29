using Mapster;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;
using PNetAuthCoreService.Application.Users.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.DeleteUser
{
    public class DeleteUserWithProfilesCommand : IRequest<ResultResponse<UserDto>>
    {
        public int Id { get; set; }

        public string Email { get; init; } = string.Empty;
    }

    public class DeleteUserWithProfilesCommandHandler : IRequestHandler<DeleteUserWithProfilesCommand, ResultResponse<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecmanApiClient _secmanApiClient;

        public DeleteUserWithProfilesCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, ISecmanApiClient secmanApiClient)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
        }

        public  async Task<ResultResponse<UserDto>> Handle(DeleteUserWithProfilesCommand request, CancellationToken cancellationToken)
        {
            //DeleteUserCommand deleteUserCommand = new DeleteUserCommand() { Email = request.Email };
            //await _secmanApiClient.DeleteUserAsync(deleteUserCommand);
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var user = await _userRepository.DeleteUserWithRelationsAsync(request.Id);
                await _unitOfWork.CommitAsync();
                return user.Adapt<UserDto>();
            }
            catch (Exception ex)
            {

                await _unitOfWork.RollbackAsync();
                throw new CommandException("Error al eliminar usuario", ex);
            }
           
        }
    }
}
