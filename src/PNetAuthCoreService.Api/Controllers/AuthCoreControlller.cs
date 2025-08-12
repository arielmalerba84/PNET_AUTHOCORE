using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Commands.CreateProcess;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetAuthCoreWithPagination;
using PNetAuthCoreService.Application.Role.Queries.GetOneMonitor;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[SwaggerTag("Controlador de listado de procesos")]
public class AuthCoreController : ControllerBase
{

    [HttpGet("GetOneProcess")]
    [SwaggerOperation("Obtener un proceso", "Detalle del proceso")]
    public Task<ResultResponse<MonitorDto>> GetProcess(ISender sender, [FromQuery] GetOneProcess query)
    {
        return sender.Send(query);
    }

    [HttpGet("GetAllWithPagination")]
    [SwaggerOperation("Obtener todos los procesos", "Listado de procesos Paginados")]
    public Task<PaginatedList<MonitorDto>> GetAllWithPagination(ISender sender, [FromQuery] GetAuthCoreWithPagination query)
    {
        return sender.Send(query);
    }

    [HttpPost("CreateProcess")]
    [SwaggerOperation("Crea un proceso nuevo", "Para volver a procesar")]
    public Task<ResultResponse<int>> CreateItem(ISender sender, CreateProcessItemCommand command)
    {
        return sender.Send(command);
    }
}
