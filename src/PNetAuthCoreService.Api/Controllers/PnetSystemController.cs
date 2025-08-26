using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.AuthCore.Commands.CreateProcess;
using PNetAuthCoreService.Application.PnetSystems.Commands.CreateSystem;
using PNetAuthCoreService.Application.PnetSystems.Commands.DeleteSystem;
using PNetAuthCoreService.Application.PnetSystems.Commands.UpdateSystem;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using PNetAuthCoreService.Application.PnetSystems.Queries;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetEnabledSystems;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetExistingSystems;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetFilteredList;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetOneSystem;
using PNetAuthCoreService.Application.PnetSystems.Queries.GetSystemsWithPagination;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PnetSystemController : ControllerBase
    {


        [HttpGet("GetOneSystem")]
        [SwaggerOperation("Obtener un sistema", "Detalle del sistema")]
        public Task<ResultResponse<PnetSystemsDto>> Getsystems(ISender sender, [FromQuery] GetOneSystem query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetSystemWithPagination")]
        [SwaggerOperation("Obtener todos los sistemas", "Listado de sistemas Paginados")]
        public Task<PaginatedList<PnetSystemsDto>> GetAllWithPagination(ISender sender, [FromQuery] GetSystemsWithPagination query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetExistingSystems")]
        [SwaggerOperation("Obtener sistemas existentes", "Listado de sistemas existentes")]
        public Task<ResultResponse<IList<PnetSystemsDto>>> GetExistingAreas(ISender sender, [FromQuery] GetExistingSystems query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetEnabledSystems")]
        [SwaggerOperation("Obtener sistemas activas", "Listado de sistemas Activos")]
        public Task<ResultResponse<IList<PnetSystemsDto>>> GetEnabledAreas(ISender sender, [FromQuery] GetEnabledSystems query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetFilteredList")]
        [SwaggerOperation("Buscar Sistema por Nombre", "Busca sistemas usando coincidencias parciales en el nombre")]
        public Task<PaginatedList<PnetSystemsDto>> GetFilteredWithPagination(ISender sender, [FromQuery] GetFilteredList query)
        {
            return sender.Send(query);
        }


        [HttpPost("CreateSystem")]
        [SwaggerOperation("Crear un sistema", "Datos del sistema")]
        public Task<ResultResponse<int>> CreateSystem(ISender sender, [FromQuery] CreateSystemCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateSystem")]
        [SwaggerOperation("Actualizar un sistema", "Formulario Sistemas")]
        public Task<ResultResponse<PnetSystemsDto>> UpdateSystem(ISender sender, [FromQuery] UpdateSystemCommand command)
        {
            return sender.Send(command);
        }


        [HttpDelete("DeleteSystem")]
        [SwaggerOperation("Eliminar un sistema", "Sistema a eliminar")]
        public Task<ResultResponse<PnetSystemsDto>> UpdateSystem(ISender sender, [FromQuery] DeleteSystemCommand command)
        {
            return sender.Send(command);
        }

    }
}
