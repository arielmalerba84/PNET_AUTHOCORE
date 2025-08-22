using Mapster;
using MapsterMapper;
using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands
{
    // No hace falta usar JsonConverter personalizado, 
    // con el CamelCaseAndSnakeCaseResolver ya funciona camelCase y snake_case
    public class AddManyRolesToProfileCommand : IRequest<ResultResponse<List<PerfilRolDto>>>
    {
        [JsonProperty("profileId")]
        public int ProfileId { get; set; }

        [JsonProperty("roleId")]
        public List<int> RoleId { get; set; } = new();
    }

    public class AddManyRolesToProfileCommandHandler : IRequestHandler<AddManyRolesToProfileCommand, ResultResponse<List<PerfilRolDto>>>
    {
        private readonly IProfileRoleRepository _profilRoleRepository;

        public AddManyRolesToProfileCommandHandler(IProfileRoleRepository profilRoleRepository)
        {
            _profilRoleRepository = profilRoleRepository;
        }

        public async Task<ResultResponse<List<PerfilRolDto>>> Handle(AddManyRolesToProfileCommand command,CancellationToken cancellationToken)
        {
            // Mapear request a entidades
            var perfilRoles = MapToPerfilRolEntities(command.ProfileId, command.RoleId);

            // Insertar en la base
            var insertedPerfilRoles = await _profilRoleRepository.AddManyAsync(perfilRoles);

            // Mapear a DTO
            var insertedPerfilRolesDto = MapToDto(insertedPerfilRoles);

            // Retornar resultado
            return ResultResponse<List<PerfilRolDto>>.Ok(insertedPerfilRolesDto);
        }

        private static List<PerfilRol> MapToPerfilRolEntities(int profileId, List<int> roleIds)
        {
            return roleIds.Select(roleId => new PerfilRol
            {
                ProfileId = profileId,
                RoleId = roleId,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            }).ToList();
        }

        private static List<PerfilRolDto> MapToDto(IEnumerable<PerfilRol> perfilRoles)
        {
            return perfilRoles.Adapt<List<PerfilRolDto>>();
        }

    }
}
