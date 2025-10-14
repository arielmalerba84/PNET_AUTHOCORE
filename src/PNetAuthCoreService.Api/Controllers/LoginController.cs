using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;
using PNetAuthCoreService.Application.Security.Commands.GenerateRecoveryToken;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Application.Security.Commands.Logout;
using PNetAuthCoreService.Application.Security.Commands.ResetPassword;
using PNetAuthCoreService.Application.Security.Commands.ValidateToken;
using PNetAuthCoreService.Application.Security.Commands.ValidateTokenJWT;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Security.Queries.GeneratePassword;
using PNetAuthCoreService.Application.Security.Queries.HealthCheck;
using PNetAuthCoreService.Application.Security.Queries.Policies;
using PNetAuthCoreService.Application.Security.Queries.SecmanRoles;
using PNetAuthCoreService.Application.Security.Queries.SecmanUsers;
using Swashbuckle.AspNetCore.Annotations;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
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
            return await sender.Send(new GetHealthCheckQuery());
        }

        [HttpGet("Policies")]
        [SwaggerOperation(
         Summary = "Mostrar las politicas de seguridad",
         Description = "Retorna las políticas de seguridad establecidas en SECMAN y fijadas por el área de Seguridad Informática")]
        public async Task<ResultResponse<PoliciesDto>> GetPolicies(ISender sender)
        {
            return await sender.Send(new GetPoliciesQuery());
        }

        [HttpGet("GetUsers")]
        [SwaggerOperation(Summary = "Mostrar los usuarios de secman",
         Description = "Retorna la lista de usuarios de secman con sus propiedades respectivas")]
        public async Task<ResultResponse<List<SecmanUserDto>>> GetUsers(ISender sender,[FromQuery]GetSecmanUsersQuery request)
        {
            return await sender.Send(request);
        }

        [HttpGet("GetRoles")]
        [SwaggerOperation(Summary = "Mostrar los roles de secman",
         Description = "Retorna la lista de roles de secman con sus propiedades respectivas")]
        public async Task<ResultResponse<SecmanRolesData>> GetRoles(ISender sender)
        {
            return await sender.Send(new GetSecmanRolesQuery());
        }


        [HttpPost("GenerateRecoveryToken")]
        [SwaggerOperation(Summary = "Generar un token de recupero",
         Description = " Generar un token de recupero para que despues en otro paso (enpoint metodo) hacer el cambio y reseteo de password con el token como parametro.")]
        public async Task<ResultResponse<RecoveryTokenDto>> GenerateRecoveryToken(ISender sender, GenerateRecoveryTokenCommand command)
        {
            return await sender.Send(command);
        }

        [HttpPost("ResetPassword")]
        [SwaggerOperation(Summary = "validar el reseteo de password",
         Description = " Invoca el segundo paso en la recuperación o desbloqueo de un usuario externo. Se requiere previamente el consumo del servicio /generate_recovery_token")]
        public async Task<ResultResponse<ResetPasswordResponseDto>> ResetPassword(ISender sender, ResetPasswordCommand command)
        {
            return await sender.Send(command);
        }

        //[HttpPost("CreateUser")]
        //public async Task<ResultResponse<SecmanCreateUserResponseDto>> CreateUser(ISender sender,[FromBody] CreateUserSecmanCommand command)
        //{
        //    return await sender.Send(command);
        //}

        //[HttpPut("DeleteUser")]
        //[SwaggerOperation(Summary = "Eliminar un usuario en Secman", Description = "Elimina un usuario por email en Secman")]
        //public async Task<ResultResponse<DeleteUserResponseDto>> DeleteUser(ISender sender,  DeleteUserCommand command)
        //{
        //    return await sender.Send(command);
        //}

        [HttpPost("Login")]
        [SwaggerOperation(Summary = "Login de usuario", Description = "Autentica un usuario en Secman")]
        public async Task<ResultResponse<LoginResponseDto>> Login(ISender sender, LoginCommand command)
        {
            return await sender.Send(command);
        }

        [HttpPost("ValidateTokenAuthCore")]
        [SwaggerOperation(Summary = "Valida el token de autenticacion del login Authcore", Description = "Verifica y valida la autenticación del “token JWT” retornado en respuesta de servicio /login")]
        public async Task<ResultResponse<bool>> ValidateToken(ISender sender, ValidateTokenJWTCommand command)
        {
            return await sender.Send(command);
        }

        //[HttpPost("ValidateTokenSecman")]
        //[SwaggerOperation(Summary = "Valida el token de autenticacion del login de secman", Description = "Verifica y valida la autenticación del “token JWT” retornado en respuesta de servicio /login")]
        //public async Task<ResultResponse<ValidateTokenResponseDto>> ValidateTokenSecman(ISender sender, ValidateTokenCommand command)
        //{
        //    return await sender.Send(command);
        //}

        [HttpPost("Logout")]
        [SwaggerOperation(Summary = "Logout del usuario en Authocore", Description = "Invoca la caducidad forzada del “token JWT” generado en el servicio /login")]
        public async Task<ResultResponse<bool>> Logout(ISender sender, LogoutCommand command) 
        {
            return await sender.Send(command);
        }
    }
}

