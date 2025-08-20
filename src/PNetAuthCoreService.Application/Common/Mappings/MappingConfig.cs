using Mapster;
using PNet.Framework.Aplication.Common.Models;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Application.Common.Mappings
{
    public static class MappingConfig
    {
        public static void RegisterMappings(TypeAdapterConfig config)
        {
            config.NewConfig<ProcessItem, MonitorDto>()
                .Map(dest => dest.ProcessDescription, src => src.ProcessDescription); // Ejemplo (puede ser automático)


            config.NewConfig<ProcessItem, LookupDto>()
                 .Map(dest => dest.Description, src => src.ProcessDescription);

            config.NewConfig<Perfil, PerfilResumenDto>()
                .Map(dest => dest.Nombre, src => src.Name); 

            config.NewConfig<Rol, RolResumenDto>()
                .Map(dest => dest.Nombre, src => src.Name); 



        }
    }
}
