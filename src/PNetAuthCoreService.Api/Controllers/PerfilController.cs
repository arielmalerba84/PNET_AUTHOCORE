using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName;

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

        [HttpGet("GetAllPerfiles")]
        [SwaggerOperation("Obtener lista de perfiles ", "Devuelve paginated list PerfilDto")]
        public  Task<PaginatedList<PerfilDto>> GetAllPerfiles(ISender sender, [FromQuery] GetAllPerfilesWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetPerfilesByName")]
        [SwaggerOperation("busqueda de perfiles ", "Devuelve paginated list PerfilDto")]
        public  Task<PaginatedList<PerfilDto>> GetPerfilesBy(ISender sender, [FromQuery] GetPerfilesByNameWithPaginationQuery query)
        {
            return sender.Send(query);
        }

        [HttpPost("CreatePerfil")]
        [SwaggerOperation("Crear un perfil", "Devuelve el perfildto creado")]
        public  Task<ResultResponse<PerfilDto>> CretePerfil(ISender sender, [FromQuery] CreatePerfilCommand command)
        {
            return sender.Send(command);
        }

    }
}
