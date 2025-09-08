using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNetAuthCoreService.Application.Profile.Commands.DeleteProfile;
using PNetAuthCoreService.Application.Profile.Commands.UpdateProfile;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesWithFilters;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilController : ControllerBase
    {


        [HttpGet("GetOnePerfilById")]
        [SwaggerOperation("Obtener un perfil by id", "Devuelve el Result response de PerfiDto")]
        public Task<ResultResponse<PerfilDto>> GetPerfilById(ISender sender, [FromQuery] GetOnePerfilById query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetActivosWithPagination")]
        [SwaggerOperation("Obtener todos los perfiles activos ", "Devuelve paginated list de perfiles vigentes")]
        public  Task<PaginatedList<PerfilDto>> GetAllWithPagination(ISender sender, [FromQuery] GetActivosWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetPerfilesByName")]
        [SwaggerOperation("Busqueda de perfiles por nombre ", "Devuelve paginated list PerfilDto")]
        public  Task<PaginatedList<PerfilDto>> GetPerfilesBy(ISender sender, [FromQuery] GetPerfilesByNameWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpPost("CreatePerfil")]
        [SwaggerOperation("Crear un perfil", "Devuelve el perfildto creado")]
        public  Task<ResultResponse<PerfilDto>> CretePerfil(ISender sender, [FromQuery] CreateProfileCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdatePerfil")]
        [SwaggerOperation("Actualizar un perfil", "Devuelve el perfildto actualizado")]
        public Task<ResultResponse<PerfilDto>> UpdatePerfil(ISender sender, [FromQuery] UpdateProfileCommand command)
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

    }
}
