using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.ValidateTokenJWT
{
    public record ValidateTokenJWTCommand : IRequest<ResultResponse<bool>>
    {
        public string Token {  get; init; } = string.Empty; 
    }

    
    public class ValidateTokenCommandHandler : IRequestHandler<ValidateTokenJWTCommand, ResultResponse<bool>>
    {
        private readonly IJwtService _jwtService;

        public ValidateTokenCommandHandler(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        public Task<ResultResponse<bool>> Handle(ValidateTokenJWTCommand request, CancellationToken cancellationToken)
        {
            var result = _jwtService.ValidateToken(request.Token);
            return Task.FromResult(result);
        }
    }
}
