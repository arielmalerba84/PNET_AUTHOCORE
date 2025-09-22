using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile;
using PNetAuthCoreService.Application.ProfileRol.Commands.DeleteProfileRole;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId;
using PNetAuthCoreService.Application.ProfileRol.Queries.GetRolesByProfileId;
using PNetAuthCoreService.Application.Role.Commands.DeleteRol;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileRolController : ControllerBase
    {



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
        public async Task<ResultResponse<List<PerfilRolDto>>> AddManyRolesToProfile(ISender sender,  AddManyRolesToProfileCommand command) 
        {
           return await  sender.Send(command);
        }

        [HttpDelete("DeleteRolToProfile")]
        [SwaggerOperation(
       Summary = "Elimina de manera logica un rol a un perfil",
       Description = "Devuelve el perfilRol eliminado")]
        public async Task<ResultResponse<PerfilRolDto>> DeleteRolProfile(ISender sender,  DeleteProfileRoleCommand command)
        {
            return await sender.Send(command);
        }

    }
}
