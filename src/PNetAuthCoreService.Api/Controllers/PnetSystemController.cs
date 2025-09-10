using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.AuthCore.Commands.CreateProcess;
using PNetAuthCoreService.Application.PNetSystems.Commands.CreateSystem;
using PNetAuthCoreService.Application.PNetSystems.Commands.DeleteSystem;
using PNetAuthCoreService.Application.PNetSystems.Commands.UpdateSystem;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using PNetAuthCoreService.Application.PNetSystems.Queries;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetEnabledSystems;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetExistingSystems;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetFilteredList;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetOneSystem;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetSystemsWithPagination;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PNetSystemController : ControllerBase
    {


        [HttpGet("GetOneSystem")]
        [SwaggerOperation("Obtener un sistema", "Detalle del sistema")]
        public Task<ResultResponse<PNetSystemsDto>> Getsystems(ISender sender, [FromQuery] GetOneSystem query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetSystemWithPagination")]
        [SwaggerOperation("Obtener todos los sistemas", "Listado de sistemas Paginados")]
        public Task<PaginatedList<PNetSystemsDto>> GetAllWithPagination(ISender sender, [FromQuery] GetSystemsWithPagination query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetExistingSystems")]
        [SwaggerOperation("Obtener sistemas existentes", "Listado de sistemas existentes")]
        public Task<ResultResponse<IList<PNetSystemsDto>>> GetExistingAreas(ISender sender, [FromQuery] GetExistingSystems query)
        {
            return sender.Send(query);
        }

        [HttpGet("GetEnabledSystems")]
        [SwaggerOperation("Obtener sistemas activas", "Listado de sistemas Activos")]
        public Task<ResultResponse<IList<PNetSystemsDto>>> GetEnabledAreas(ISender sender, [FromQuery] GetEnabledSystems query)
        {
            return sender.Send(query);
        }


        [HttpGet("GetFilteredList")]
        [SwaggerOperation("Buscar Sistema por Nombre", "Busca sistemas usando coincidencias parciales en el nombre")]
        public Task<PaginatedList<PNetSystemsDto>> GetFilteredWithPagination(ISender sender, [FromQuery] GetFilteredList query)
        {
            return sender.Send(query);
        }


        [HttpPost("CreateSystem")]
        [SwaggerOperation("Crear un sistema", "Datos del sistema")]
        public Task<ResultResponse<int>> CreateSystem(ISender sender,  CreateSystemCommand command)
        {
            return sender.Send(command);
        }

        [HttpPut("UpdateSystem")]
        [SwaggerOperation("Actualizar un sistema", "Formulario Sistemas")]
        public Task<ResultResponse<PNetSystemsDto>> UpdateSystem(ISender sender, UpdateSystemCommand command)
        {
            return sender.Send(command);
        }


        [HttpDelete("DeleteSystem")]
        [SwaggerOperation("Eliminar un sistema", "Sistema a eliminar")]
        public Task<ResultResponse<PNetSystemsDto>> UpdateSystem(ISender sender, DeleteSystemCommand command)
        {
            return sender.Send(command);
        }

    }
}
