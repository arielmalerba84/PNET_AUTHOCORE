using Mapster;
using PNet.Framework.Aplication.Common.Models;
using PNetauthCoreService.Application.authCore.Dto;
using PNetauthCoreService.Domain.Entities;

namespace PNetauthCoreService.Application.Common.Mappings
{
    public static class MappingConfig
    {
        public static void RegisterMappings(TypeAdapterConfig config)
        {
            config.NewConfig<ProcessItem, MonitorDto>()
                .Map(dest => dest.ProcessDescription, src => src.ProcessDescription); // Ejemplo (puede ser automático)


            config.NewConfig<ProcessItem, LookupDto>()
                 .Map(dest => dest.Description, src => src.ProcessDescription);

        }
    }
}
