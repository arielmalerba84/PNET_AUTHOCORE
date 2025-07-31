using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.AuthCore.Commands.CreateRol;
using PNetAuthCoreService.Application.AuthCore.Commands.DeleteRol;
using PNetAuthCoreService.Application.AuthCore.Commands.UdpdateRol;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.AuthCore.Queries.GetAllRoles;
using PNetAuthCoreService.Application.AuthCore.Queries.GetOneMonitor;
using PNetAuthCoreService.Application.AuthCore.Queries.GetOneRole;
using PNetAuthCoreService.Application.AuthCore.Queries.GetRolByName;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        [HttpGet("GetOneRolById")]
        [SwaggerOperation("Obtener un rol by Id ","Devuelve el RolDto")]
        public Task<ResultResponse<RolDto>> GetRolById(ISender sender, [FromQuery] GetOneRolById query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetRolesByName")]
        [SwaggerOperation("Obtener roles by Name ", "Devuelve el paginado con los RolesDto")]
        public Task<PaginatedList<RolDto>> GetRolesByName(ISender sender, [FromQuery] GetRolesByNameWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetAllRoles")]
        [SwaggerOperation("Obtener lista de roles ", "Devuelve list RolDto")]
        public Task<PaginatedList<RolDto>> GetAllRoles(ISender sender, [FromQuery] GetAllRolesWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpPost("CreateRol")]
        [SwaggerOperation("Crear un rol", "Devuelve el rolDto creado")]
        public Task<ResultResponse<RolDto>> CreteRol(ISender sender, [FromQuery] CreateRolCommand query)
        {
            return sender.Send(query);
        }

        [HttpPut("UpdateRol")]
        [SwaggerOperation("Actualizar un rol", "Devuelve el rolDto actualizado")]
        public Task<ResultResponse<RolDto>> UpdateRol(ISender sender, [FromQuery] UpdateRolCommand query)
        {
            return sender.Send(query);
        }

        [HttpDelete("DeleteRol")]
        [SwaggerOperation("borrado logico de un rol", "Devuelve el rolDto actualizado con IsDeleted valor true")]
        public Task<ResultResponse<RolDto>> Delete(ISender sender, [FromQuery] DeleteRolCommand query)
        {
            return sender.Send(query);
        }
    }
}
