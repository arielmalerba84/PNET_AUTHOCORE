using Mapster;
using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Commands.AddManyRolesToProfile
{
    // 📌 Comando que recibe el perfil y la lista de roles a asignar
    public class AddManyRolesToProfileCommand : IRequest<ResultResponse<List<PerfilRolDto>>>
    {
        [JsonProperty("profileId")]
        public int ProfileId { get; set; }

        [JsonProperty("roleId")]
        public List<int> RoleId { get; set; } = new();
    }

    // 📌 Handler que procesa la asignación o reactivación de roles
    public class AddManyRolesToProfileCommandHandler
        : IRequestHandler<AddManyRolesToProfileCommand, ResultResponse<List<PerfilRolDto>>>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;

        public AddManyRolesToProfileCommandHandler(IProfileRoleRepository profileRoleRepository)
        {
            _profileRoleRepository = profileRoleRepository;
        }

       
        public async Task<ResultResponse<List<PerfilRolDto>>> Handle(
            AddManyRolesToProfileCommand command,
            CancellationToken cancellationToken)
        {
            // Procesa todos los roles (agregar o reactivar) para el perfil
            var perfilRoles = await AddOrReactivateRolesAsync(command.ProfileId, command.RoleId.Distinct().ToList());

            // Convierte entidades a DTO para devolver al cliente
            var resultDto = MapToDto(perfilRoles);

            return ResultResponse<List<PerfilRolDto>>.Ok(resultDto);
        }

        // Procesa la lista de roles: crea nuevos o reactiva existentes
        private async Task<List<PerfilRol>> AddOrReactivateRolesAsync(int profileId, List<int> roleIds)
        {
            var resultList = new List<PerfilRol>();

            foreach (var roleId in roleIds)
            {
                var perfilRol = await CreateOrReactivateRoleAsync(profileId, roleId);
                resultList.Add(perfilRol);
            }

            return resultList;
        }

        // Crea un rol si no existe, o lo reactiva si estaba eliminado
        private async Task<PerfilRol> CreateOrReactivateRoleAsync(int profileId, int roleId)
        {
            var existing = await _profileRoleRepository.GetOneIncludingDeletedAsync(pr =>
                pr.ProfileId == profileId &&
                pr.RoleId == roleId);

            if (existing != null)
            {
                if (existing.IsDeleted)
                {
                    await ReactivateRoleAsync(existing); // Caso: estaba borrado → reactivamos
                }
                return existing; // Caso: ya existía activo → devolvemos
            }

            return await CreateRoleAsync(profileId, roleId); // Caso: no existía → creamos
        }

        // Reactiva un rol que estaba borrado lógicamente
        private async Task ReactivateRoleAsync(PerfilRol perfilRol)
        {
            perfilRol.IsDeleted = false;
            await _profileRoleRepository.UpdateAsync(perfilRol);
        }

        //  Crea un nuevo rol para el perfil
        private async Task<PerfilRol> CreateRoleAsync(int profileId, int roleId)
        {
            var newPerfilRol = new PerfilRol
            {
                ProfileId = profileId,
                RoleId = roleId,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _profileRoleRepository.AddAsync(newPerfilRol);
            return newPerfilRol;
        }

        //  Convierte lista de entidades a DTOs
        private static List<PerfilRolDto> MapToDto(IEnumerable<PerfilRol> perfilRoles)
        {
            return perfilRoles.Adapt<List<PerfilRolDto>>();
        }
    }
}
