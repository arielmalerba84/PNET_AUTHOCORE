using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetRolesByProfileId;
using PNetAuthCoreService.Application.UserPNetSystems.Dto;
using PNetAuthCoreService.Application.UserPNetSystems.Queries;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPNetSystemController : ControllerBase
    {


        [HttpGet("{UserId}/Systems")]
        [SwaggerOperation(
         Summary = "Obtener los roles que tiene un perfil",
         Description = "Devuelve listado de roles")]

        public async Task<ResultResponse<List<PnetSystemResumeDto>>> GetActiveSystemsByUserId(ISender sender, [FromRoute] GetSystemsByUserIdQuery query)
        {
            return await sender.Send(query);
        }
    }
}
