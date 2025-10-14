using Mapster;
using PNet.Framework.Aplication.Common.Models;
using PNetAuthCoreService.Application.Profile.Commands.UpdateProfile;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.Role.Commands.CreateRol;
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



            // Mapping List<Rol> -> AvailableRolesByPerfilDto
            config.NewConfig<List<Rol>, AvailableRolesByPerfilDto>()
                .Map(dest => dest.Roles, src => src.Adapt<List<RolResumenDto>>());

           



        }
    }
}
