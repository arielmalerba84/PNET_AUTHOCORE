using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Models;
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

        [HttpGet("GetAllRolesByDescription")]
        [SwaggerOperation("Obtener roles con descripcion ", "Devuelve los roles con la descripcion name para el select combo")]
        public Task<IList<LookupDto>> GetRolesByName(ISender sender, [FromQuery] GetAllRolesWithSelectComboQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetAllWithPagination")]
        [SwaggerOperation("Obtener todos los roles", "Devuelve lista de Roles ")]
        public Task<PaginatedList<RolDto>> GetAllWithPagination(ISender sender, [FromQuery] GetAllWithPaginationQuery query)
        {
            return sender.Send(query);
        }
        [Authorize]
        [HttpPost("CreateRol")]
        [SwaggerOperation("Crear un rol", "Devuelve el rolDto creado")]
        public Task<ResultResponse<RolDto>> CreteRol([FromServices] ISender sender, [FromBody] CreateRolCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateRol")]
        [SwaggerOperation("Actualizar un rol", "Devuelve el rolDto actualizado")]
        public Task<ResultResponse<RolDto>> UpdateRol(ISender sender,  UpdateRolCommand command)
        {
            return sender.Send(command);
        }

        [HttpDelete("DeleteRol")]
        [SwaggerOperation("borrado logico de un rol", "Devuelve el rolDto actualizado con IsDeleted valor true")]
        public Task<ResultResponse<RolDto>> Delete(ISender sender, [FromQuery] DeleteRolCommand command)
        {
            return sender.Send(command);
        }
    }
}
