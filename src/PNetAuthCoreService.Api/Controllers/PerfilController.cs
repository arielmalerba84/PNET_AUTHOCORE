using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNetAuthCoreService.Application.Profile.Commands.DeleteProfile;
using PNetAuthCoreService.Application.Profile.Commands.UpdateProfile;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesWithFilters;
using PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile;
using PNetAuthCoreService.Application.ProfileRol.Commands.DeleteProfileRole;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetRolesByProfileId;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilController : ControllerBase
    {


        [Authorize]
        [HttpGet("GetOnePerfilById")]
        [SwaggerOperation("Obtener un perfil by id", "Devuelve el Result response de PerfiDto")]
        public Task<ResultResponse<PerfilDto>> GetPerfilById(ISender sender, [FromQuery] GetOnePerfilById query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetAllWithPagination")]
        [SwaggerOperation("Obtener todos los perfiles", "Devuelve paginated list de perfiles vigentes")]
        public  Task<PaginatedList<PerfilDto>> GetAllWithPagination(ISender sender, [FromQuery] GetAllWithPaginationQuery query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetAllPerfilesByDescripcion")]
        [SwaggerOperation("Obtener todos los perfiles por descripcion", "Devuelve todos los perfiles con su nombre descripcion")]
        public Task<IList<LookupDto>> GetAllWithCombo(ISender sender, [FromQuery] GetAllWithSelectComboQuery query)
        {
            return sender.Send(query);
        }

        //[HttpGet("GetPerfilesByName")]
        //[SwaggerOperation("Busqueda de perfiles por nombre ", "Devuelve paginated list PerfilDto")]
        //public  Task<PaginatedList<PerfilDto>> GetPerfilesBy(ISender sender, [FromQuery] GetPerfilesByNameWithPaginationQuery query)
        //{
        //    return sender.Send(query);
        //}

        [HttpPost("CreatePerfil")]
        [SwaggerOperation("Crear un perfil", "Devuelve el perfildto creado")]
        public  Task<ResultResponse<PerfilDto>> CretePerfil(ISender sender,CreateProfileCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdatePerfil")]
        [SwaggerOperation("Actualizar un perfil", "Devuelve el perfildto actualizado")]
        public Task<ResultResponse<PerfilDto>> UpdatePerfil(ISender sender,UpdateProfileCommand command)
        {
            return sender.Send(command);
        }

        [HttpDelete("DeletePerfil")]
        [SwaggerOperation("borrado logico de un rol", "Devuelve el rolDto actualizado con IsDeleted valor true")]
        public Task<ResultResponse<PerfilDto>> Delete(ISender sender, [FromQuery] DeleteProfileCommand command)
        {
            return sender.Send(command);
        }



        [HttpGet("GetPerfilesByFilters")]
        [SwaggerOperation("Filtrar perfiles por nombre (mín. 5 caracteres) y vigencia",
        "Devuelve un paginado con los Perfilesdto filtrados")]
        public Task<PaginatedList<PerfilDto>> GetPerfilesByFilters(ISender sender, [FromQuery] GetPerfilesByFiltersWithPaginationQuery query)
        {
            return sender.Send(query);
        }


        [HttpGet("{ProfileId}/Roles")]
        [SwaggerOperation(
         Summary = "Obtener los roles que tiene un perfil",
         Description = "Devuelve listado de roles")]

        public async Task<ResultResponse<RolesByProfileDto>> GetRolesByProfileId(ISender sender, [FromRoute] GetRolesByProfileIdQuery query)
        {
            return await sender.Send(query);
        }

        [HttpGet("systems/AvaiableRolesByPerfil")]
        [SwaggerOperation(
        Summary = "Obtener los roles disponibles que tiene un perfil",
        Description = "Devuelve listado de roles disponibles para asignar")]

        public async Task<IList<LookupDto>> GetAvailableRolesByProfileId(ISender sender, [FromQuery] GetAvaibleRolesByProfileIdQuery query)
        {
            return await sender.Send(query);
        }

        [HttpPost("AddManyRoles")]
        [SwaggerOperation(
        Summary = "Insertar roles a un perfil",
        Description = "Devuelve listado de los insertados")]
        public async Task<ResultResponse<List<PerfilRolDto>>> AddManyRolesToProfile(ISender sender, AddManyRolesToProfileCommand command)
        {
            return await sender.Send(command);
        }

        [HttpDelete("DeleteRolToProfile")]
        [SwaggerOperation(
       Summary = "Elimina de manera logica un rol a un perfil",
       Description = "Devuelve el perfilRol eliminado")]
        public async Task<ResultResponse<PerfilRolDto>> DeleteRolProfile(ISender sender, DeleteProfileRoleCommand command)
        {
            return await sender.Send(command);
        }

    }
}
