using Mapster;
using PNet.Framework.Aplication.Common.Models;
using PNetAuthCoreService.Application.Profile.Commands.UpdateProfile;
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



            // Mapping List<Rol> -> AvailableRolesByPerfilDto
            config.NewConfig<List<Rol>, AvailableRolesByPerfilDto>()
                .Map(dest => dest.Roles, src => src.Adapt<List<RolResumenDto>>());

            //// UpdateProfileCommand → Perfil
            //TypeAdapterConfig<UpdateProfileCommand, Perfil>
            //    .NewConfig()
            //    .Ignore(dest => dest.PNetSystem) // ignoramos la navegación
            //    .Ignore(dest => dest.PerfilRoles) // opcional, para evitar problemas con listas
            //    .IgnoreNonMapped(true); // ignora cualquier otra propiedad sin match exacto

        }
    }
}
