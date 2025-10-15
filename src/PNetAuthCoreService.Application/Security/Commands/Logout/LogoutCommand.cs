using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Logout
{
    public record LogoutCommand : IRequest<ResultResponse<bool>>
    {
        public string token {  get; init; } = string.Empty;
    }

    public class logoutCommandHandler : IRequestHandler<LogoutCommand, ResultResponse<bool>> 
    { 
        private readonly IJwtService _jwtService;

        public logoutCommandHandler(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        public Task<ResultResponse<bool>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
          var rst =  _jwtService.Logout(request.token);
          return  Task.FromResult(rst);
        }
    }
}
