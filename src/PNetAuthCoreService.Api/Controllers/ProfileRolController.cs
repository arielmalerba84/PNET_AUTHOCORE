using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.ProfileRol.Queries;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileRolController : ControllerBase
    {

   

        [HttpGet("RolesbyProfileId")]
        [SwaggerOperation(
         Summary = "Obtener los roles que tiene un perfil",
         Description = "Devuelve listado de roles")]
        
        public async Task<ResultResponse<GetRolesByProfileDto>> GetRolesByProfileId(ISender sender, [FromQuery] GetRolesByProfileIdQuery query)
        {
            return await sender.Send(query);
        }


    }
}
