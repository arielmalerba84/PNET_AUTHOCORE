using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Commands.DeleteUser;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Users.Queries.GetByNameAsync;
using PNetAuthCoreService.Application.Users.Queries.GetExistingAsync;
using PNetAuthCoreService.Application.Users.Queries.GetOneUser;
using PNetAuthCoreService.Application.Users.Queries.GetUserWithPagination;
using PNetAuthCoreService.Application.UserStates.Dto;
using PNetAuthCoreService.Application.UserStates.Queries.GetUserStates;
using Swashbuckle.AspNetCore.Annotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetOneUSer")]
        [SwaggerOperation("Obtener un usuario", "Detalle del Usuario")]
        public Task<ResultResponse<UserDto>> GetUser(ISender sender, [FromQuery] GetOneUserQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetUserWithPagination")]
        [SwaggerOperation("Obtener todos los usuarios", "Listado de Usuarios Paginadas")]
        public Task<PaginatedList<UserDto>> GetAllWithPagination(ISender sender, [FromQuery] GetUserWithPaginationQuery query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetFilteredWithPagination")]
        [SwaggerOperation("Buscar Sistema por Nombre", "Busca sistemas usando coincidencias parciales en el nombre y/o estado")]
        public Task<PaginatedList<UserDto>> GetFilteredWithPagination(ISender sender, [FromQuery] GetByNameUser query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetUSerStatesByName")]
        [SwaggerOperation("Obtener estados de Usuario by Name ", "Devuelve el paginado con los UserStatesDto")]
        public Task<PaginatedList<UserStatesDto>> GetUserStates(ISender sender, [FromQuery] GetUserStatesQuery query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetExistingUser")]
        [SwaggerOperation("Obtener usuarios existentes", "Listado de usuarios existentes")]
        public Task<ResultResponse<IList<UserDto>>> GetExistingUsers(ISender sender, [FromQuery] GetExistingUser query)
        {
            return sender.Send(query);
        }

        [HttpPost("internal")]
        public async Task<IActionResult> CreateInternalUser([FromBody] InternalUserDto request)
        {
            var command = new CreateInternalUserCommand(request);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("Usuario Externo")]
        public async Task<IActionResult> CreateExternalUser([FromBody] ExternalUserDto request)
        {
            var command = new CreateExternalUserCommand(request);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }



        [HttpPost("CreateUserCommand")]
      
        [SwaggerOperation("Crear un usuario", "Datos del usuario")]
        public Task<ResultResponse<UserDto>> CreateUser(ISender sender, [FromQuery] CreateUserCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateUserCommand")]
        [SwaggerOperation("Actualizar un usuario", "Formulario usuario")]
        public Task<ResultResponse<UserDto>> UpdateUser(ISender sender, [FromQuery] UpdateUserCommand command)
        {
            return sender.Send(command);
        }


        [HttpDelete("DeleteUserCommand")]
        [SwaggerOperation("Actualizar un sistema", "dfdfdf")]
        public Task<ResultResponse<UserDto>> DeleteUser(ISender sender, [FromQuery] DeleteUserCommand command)
        {
            return sender.Send(command);
        }


    }
}
