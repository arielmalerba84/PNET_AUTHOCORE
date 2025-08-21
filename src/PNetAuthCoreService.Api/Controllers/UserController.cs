using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Commands.DeleteUser;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Application.Users.Queries.GetByNameAsync;
using PNetAuthCoreService.Application.Users.Queries.GetEnabledAsync;
using PNetAuthCoreService.Application.Users.Queries.GetExistingAsync;
using PNetAuthCoreService.Application.Users.Queries.GetOneUser;
using PNetAuthCoreService.Application.Users.Queries.GetUserWithPagination;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {



        [HttpGet("GetOneUSer")]
        [SwaggerOperation("Obtener un usuario", "Detalle del Usuario")]
        public Task<ResultResponse<UserDto>> GetUser(ISender sender, [FromQuery] GetOneUserQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetUserWithPagination")]
        [SwaggerOperation("Obtener todos los usuarios", "Listado de Usuarios Paginadas")]
        public Task<PaginatedList<UserDto>> GetAllWithPagination(ISender sender, [FromQuery] GetUserWithPagination query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetFilteredWithPagination")]
        [SwaggerOperation("Buscar Sistema por Nombre", "Busca sistemas usando coincidencias parciales en el nombre")]
        public Task<PaginatedList<UserDto>> GetFilteredWithPagination(ISender sender, [FromQuery] GetByNameUser query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetExistingUser")]
        [SwaggerOperation("Obtener usuarios existentes", "Listado de usuarios existentes")]
        public Task<ResultResponse<IList<UserDto>>> GetExistingUsers(ISender sender, [FromQuery] GetExistingUser query)
        {
            return sender.Send(query);
        }

        //[HttpGet("GetEnabledUser")]
        //[SwaggerOperation("Obtener Usuarios activos", "Listado de usuarios Activos")]
        //public Task<ResultResponse<IList<UserDto>>> GetEnabledUsers(ISender sender, [FromQuery] GetEnabledUser query)
        //{
        //    return sender.Send(query);
        //}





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
