using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetauthCoreService.Application.authCore.Commands.CreateProcess;
using PNetauthCoreService.Application.authCore.Dto;
using PNetauthCoreService.Application.authCore.Queries.GetauthCoreWithPagination;
using PNetauthCoreService.Application.authCore.Queries.GetOneMonitor;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetauthCoreService.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[SwaggerTag("Controlador de listado de procesos")]
public class authCoreController : ControllerBase
{

    [HttpGet("GetOneProcess")]
    [SwaggerOperation("Obtener un proceso", "Detalle del proceso")]
    public Task<ResultResponse<MonitorDto>> GetProcess(ISender sender, [FromQuery] GetOneProcess query)
    {
        return sender.Send(query);
    }

    [HttpGet("GetAllWithPagination")]
    [SwaggerOperation("Obtener todos los procesos", "Listado de procesos Paginados")]
    public Task<PaginatedList<MonitorDto>> GetAllWithPagination(ISender sender, [FromQuery] GetauthCoreWithPagination query)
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
