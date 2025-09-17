using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Common.Attributes;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationServiceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RegistrationServiceController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("Usuario Interno")]
        [ApiKeyAuth]
        public async Task<IActionResult> CreateInternalUser([FromBody] InternalUserDto request)
        {
            var command = new CreateInternalUserCommand(request);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("Usuario Externo")]
        [ApiKeyAuth]
        public async Task<IActionResult> CreateExternalUser([FromBody] ExternalUserDto request)
        {
            var command = new CreateExternalUserCommand(request);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
