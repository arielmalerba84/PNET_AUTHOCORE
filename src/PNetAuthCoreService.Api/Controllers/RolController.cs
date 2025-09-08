using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Commands.CreateRol;
using PNetAuthCoreService.Application.Role.Commands.DeleteRol;
using PNetAuthCoreService.Application.Role.Commands.UdpdateRol;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetAllRoles;
using PNetAuthCoreService.Application.Role.Queries.GetOneMonitor;
using PNetAuthCoreService.Application.Role.Queries.GetOneRole;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Application.Role.Queries.GetRolesByFilters;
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
        public Task<PaginatedList<RolDto>> GetRolesByName(ISender sender, [FromQuery] GetPefilesByNameWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetActivosWithPagination")]
        [SwaggerOperation("Obtener todos los roles activos", "Devuelve lista de Roles vigentes")]
        public Task<PaginatedList<RolDto>> GetAllWithPagination(ISender sender, [FromQuery] GetActivosWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpPost("CreateRol")]
        [SwaggerOperation("Crear un rol", "Devuelve el rolDto creado")]
        public Task<ResultResponse<RolDto>> CreteRol(ISender sender, [FromQuery] CreateRolCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateRol")]
        [SwaggerOperation("Actualizar un rol", "Devuelve el rolDto actualizado")]
        public Task<ResultResponse<RolDto>> UpdateRol(ISender sender, [FromQuery] UpdateRolCommand command)
        {
            return sender.Send(command);
        }

        [HttpDelete("DeleteRol")]
        [SwaggerOperation("borrado logico de un rol", "Devuelve el rolDto actualizado con IsDeleted valor true")]
        public Task<ResultResponse<RolDto>> Delete(ISender sender, [FromQuery] DeleteRolCommand command)
        {
            return sender.Send(command);
        }

        [HttpGet("GetRolesByFilters")]
        [SwaggerOperation("Filtrar roles por nombre (mín. 5 caracteres) y vigencia",
        "Devuelve un paginado con los RolesDto filtrados")]
        public Task<PaginatedList<RolDto>> GetRolesByFilters(ISender sender,[FromQuery] GetRolesByFiltersWithPaginationQuery query)
        {
            return sender.Send(query);
        }
    }
}
