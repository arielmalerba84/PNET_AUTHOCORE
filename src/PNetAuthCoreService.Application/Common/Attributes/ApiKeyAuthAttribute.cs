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
            var systemRepository = context.HttpContext.RequestServices.GetRequiredService<IPNetSystemRepository>();
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<ApiKeyAuthAttribute>>();

          
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey) ||
                string.IsNullOrEmpty(extractedApiKey))
            {
                logger.LogWarning("API Key no proporcionada en el header X-API-KEY");
                context.Result = new UnauthorizedObjectResult("API Key no proporcionada en el header X-API-KEY");
                return;
            }

            
            string? systemCode = null;

            
            if (context.ActionArguments.TryGetValue("request", out var requestObject))
            {
               
                var systemCodeProperty = requestObject!.GetType()!.GetProperty("SystemCode")!;
                if (systemCodeProperty != null)
                {
                    systemCode = systemCodeProperty.GetValue(requestObject) as string;
                }
            }

          
            if (string.IsNullOrEmpty(systemCode))
            {
            
                systemCode = context.HttpContext.Request.Query["systemCode"];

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

            
            var system = await systemRepository.GetOneAsync(s => s.SystemCode.ToLower() == systemCode.ToLower());

          


            if (system == null)
            {
                logger.LogWarning("Sistema no encontrado: {SystemCode}", systemCode);
                context.Result = new UnauthorizedObjectResult("Sistema no válido");
                return;
            }

          
            if (string.IsNullOrEmpty(system.RegistrationXApiKey) || system.RegistrationXApiKey != extractedApiKey)
            {
                logger.LogWarning("API Key inválida para sistema {SystemCode}. Esperada: {Expected}, Recibida: {Received}",
                    systemCode, system.RegistrationXApiKey, extractedApiKey);
                context.Result = new UnauthorizedObjectResult("API Key inválida");
                return;
            }

            logger.LogInformation("API Key validada exitosamente para sistema: {SystemCode}", systemCode);
            await next();
        }
    }
}
