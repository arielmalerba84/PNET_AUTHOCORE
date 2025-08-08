using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Security.Queries.GeneratePassword;
using PNetAuthCoreService.Application.Security.Queries.HealthCheck;
using PNetAuthCoreService.Application.Security.Queries.Policies;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecmanController : ControllerBase
    {
        [HttpGet("GeneratePassword")]
        [SwaggerOperation(
           Summary = "Generar contraseña segura",
           Description = "Devuelve una contraseña que cumple con los criterios de Seguridad establecidos")]
        public async Task<ResultResponse<GeneratePasswordDto>> GeneratePassword(ISender sender)
        {
           return await sender.Send(new GeneratePasswordQuery());
        }

        [HttpGet("HealthCheck")]
        [SwaggerOperation(
         Summary = "Verifica el estado de los servicios de Secman",
         Description = "Devuelve su estado actual")]
        public async Task<ResultResponse<HealthCheckDto>> GetHealthCheck(ISender sender)
        {
            return await sender.Send( new GetHealthCheckQuery());
        }

        [HttpGet("Policies")]
        [SwaggerOperation(
         Summary = "Mostrar las politicas de seguridad",
         Description = "Retorna las políticas de seguridad establecidas en SECMAN y fijadas por el área de Seguridad Informática")]
        public async Task<ResultResponse<PoliciesDto>> GetPolicies(ISender sender)
        {
            return await sender.Send(new GetPoliciesQuery());
        }
    }
}
