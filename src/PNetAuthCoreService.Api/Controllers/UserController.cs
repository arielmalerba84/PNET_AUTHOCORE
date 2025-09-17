using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Commands.DeleteUser;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Application.Users.Queries.GetByNameAsync;
using PNetAuthCoreService.Application.Users.Queries.GetExistingAsync;
using PNetAuthCoreService.Application.Users.Queries.GetOneUser;
using PNetAuthCoreService.Application.Users.Queries.GetUserWithPagination;
using PNetAuthCoreService.Application.UserStates.Dto;
using PNetAuthCoreService.Application.UserStates.Queries.GetUserStates;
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


        [HttpPost("CreateUserCommand")]

        [SwaggerOperation("Crear un usuario", "Datos del usuario")]
        public Task<ResultResponse<UserDto>> CreateUser(ISender sender, CreateUserCommand command)
        {
            return sender.Send(command);
        }




        [HttpPost("CreateExternalUserWithSystemProfiles")]
        
        [SwaggerOperation("Crear un usuario externo con sus perfiles de sistema", "Datos del usuario")]
        public Task<ResultResponse<CreateUserExternalResponseDto>> CreateExternalUserWithSystemProfiles(ISender sender, CreateExternalUserWithRelationsCommand command)
        {
            return sender.Send(command);
        }

        [HttpPost("CreateInternalUserWithSystemProfiles")]

        [SwaggerOperation("Crear un usuario interno con sus perfiles de sistema", "Datos del usuario")]
        public  Task<ResultResponse<CreateInternalUserResponseDto>> CreateInternalUserWithSystemProfiles(ISender sender,CreateInternalUserWithProfilesCommand command)
        {
            return sender.Send(command);
        }


        [HttpPut("UpdateInternalUserWithSystemProfiles")]

        [SwaggerOperation("Actualiza los perfiles de sistema del usuario interno", "Datos del usuario con sus perfiles actualizados")]
        public Task<ResultResponse<UpdateInternalUserResponseDto>> UpdateInternalUserWithSystemProfiles(ISender sender, UpdateInternalUserProfilesCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateExternallUserWithSystemProfiles")]

        [SwaggerOperation("Actualiza los perfiles de sistema del usario externo", "Datos del usuario con sus perfiles actualizados")]
        public Task<ResultResponse<UpdateExternalUserResponseDto>> UpdateInternalUserWithSystemProfiles(ISender sender, UpdateExternalUserProfilesCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateUserCommand")]
        [SwaggerOperation("Actualizar un usuario", "Formulario usuario")]
        public Task<ResultResponse<UserDto>> UpdateUser(ISender sender,  UpdateUserCommand command)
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
