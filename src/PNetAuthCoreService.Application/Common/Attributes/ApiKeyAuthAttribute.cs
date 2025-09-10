using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Common.Attributes
{

    public class ApiKeyAuthAttribute : Attribute, IAsyncActionFilter
    {
        private const string ApiKeyHeaderName = "X-API-KEY";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var systemRepository = context.HttpContext.RequestServices.GetRequiredService<IPnetSystemRepository>();
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<ApiKeyAuthAttribute>>();

            // 1️⃣ Validar API Key desde el header
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey) ||
                string.IsNullOrEmpty(extractedApiKey))
            {
                logger.LogWarning("API Key no proporcionada en el header X-API-KEY");
                context.Result = new UnauthorizedObjectResult("API Key no proporcionada en el header X-API-KEY");
                return;
            }

            // 2️⃣ Obtener SystemCode desde los parámetros del action
            string? systemCode = null;

            // Intentar obtener SystemCode de los argumentos del action
            if (context.ActionArguments.TryGetValue("request", out var requestObject))
            {
                // Usar reflexión para obtener SystemCode del DTO
                var systemCodeProperty = requestObject!.GetType()!.GetProperty("SystemCode")!;
                if (systemCodeProperty != null)
                {
                    systemCode = systemCodeProperty.GetValue(requestObject) as string;
                }
            }

            // Si no se encontró, buscar en otros lugares
            if (string.IsNullOrEmpty(systemCode))
            {
                // Buscar en query string
                systemCode = context.HttpContext.Request.Query["systemCode"];

                // Buscar en route values
                if (string.IsNullOrEmpty(systemCode))
                {
                    systemCode = context.HttpContext.Request.RouteValues["systemCode"] as string;
                }
            }

            if (string.IsNullOrEmpty(systemCode))
            {
                logger.LogWarning("SystemCode no proporcionado");
                context.Result = new BadRequestObjectResult("SystemCode no proporcionado");
                return;
            }

            logger.LogInformation("SystemCode obtenido: {SystemCode}", systemCode);

            // 3️⃣ Buscar el sistema en la base de datos
            var system = await systemRepository.GetOneAsync(s => s.SystemCode.ToLower() == systemCode.ToLower());

           // var system2 =   await systemRepository.GetAllAsync();


            if (system == null)
            {
                logger.LogWarning("Sistema no encontrado: {SystemCode}", systemCode);
                context.Result = new UnauthorizedObjectResult("Sistema no válido");
                return;
            }

            // 4️⃣ Validar API Key contra la base de datos
            if (string.IsNullOrEmpty(system.SystemXApiKey) || system.SystemXApiKey != extractedApiKey)
            {
                logger.LogWarning("API Key inválida para sistema {SystemCode}. Esperada: {Expected}, Recibida: {Received}",
                    systemCode, system.SystemXApiKey, extractedApiKey);
                context.Result = new UnauthorizedObjectResult("API Key inválida");
                return;
            }

            logger.LogInformation("API Key validada exitosamente para sistema: {SystemCode}", systemCode);
            await next();
        }
    }
}
