using Ardalis.GuardClauses;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Exceptions;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.UpdateProfile
{
    public record class UpdateProfileCommand : IRequest<ResultResponse<PerfilDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ProfileCode { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PNetSystemId { get; set; }
        public List<int> Roles { get; set; } = new List<int>(); // Roles a mantener
    }

    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeHelper _dateTimeHelper;

        public UpdateProfileCommandHandler(
            IPerfilRepository perfilRepository,
            IProfileRoleRepository profileRoleRepository,
            IUnitOfWork unitOfWork,
            IDateTimeHelper dateTimeHelper)
        {
            _perfilRepository = perfilRepository;
            _profileRoleRepository = profileRoleRepository;
            _unitOfWork = unitOfWork;
            _dateTimeHelper = dateTimeHelper;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // -----------------------------
                // 1️ Traer perfil con roles activos
                // -----------------------------
                var perfilDb = await _perfilRepository
                    .GetAllQueryable()
                    .Include(p => p.PerfilRoles) // trae solo activos
                    .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);


                // -----------------------------
                // 2️ Actualizar campos simples del perfil
                // -----------------------------
                perfilDb!.Name = command.Name;
                perfilDb.Description = command.Description;
                perfilDb.ProfileCode = command.ProfileCode;
                perfilDb.PNetSystemId = command.PNetSystemId;
                perfilDb.DateFrom = _dateTimeHelper.ToDateOnly(command.DateFrom);
                perfilDb.DateTo = command.DateTo.HasValue
                    ? _dateTimeHelper.ToDateOnly(command.DateTo.Value)
                    : null;
                perfilDb.UpdateAt = DateTime.UtcNow.ToArgentinaTime();

                perfilDb.PerfilRoles ??= new List<PerfilRol>();
                var existingRoles = perfilDb.PerfilRoles.ToList();
                var newRoleIds = command.Roles.ToHashSet();

                // -----------------------------
                // 3️ Marcar roles que ya no existen en la lista como eliminados
                // -----------------------------
                foreach (var perfilRol in existingRoles)
                {
                    if (!newRoleIds.Contains(perfilRol.RoleId))
                        perfilRol.IsDeleted = true; // eliminación lógica
                }

                // -----------------------------
                // 4️ Agregar o reactivar roles nuevos
                // -----------------------------
                foreach (var roleId in newRoleIds)
                {
                    // a) Verificar si ya existe activo
                    var existingActive = existingRoles.FirstOrDefault(r => r.RoleId == roleId);
                    if (existingActive != null)
                        continue; // ya activo, no hacer nada

                    // b) Verificar si existe eliminado (para reactivación)
                    var existingDeleted = await _profileRoleRepository
                        .GetOneIncludingDeletedAsync(r => r.ProfileId == perfilDb.Id && r.RoleId == roleId);

                    if (existingDeleted != null)
                    {
                        // Reactivar rol eliminado
                        existingDeleted.IsDeleted = false;
                      
                    }
                    else
                    {
                        // Crear nuevo rol
                        perfilDb.PerfilRoles.Add(new PerfilRol
                        {
                            ProfileId = perfilDb.Id,
                            RoleId = roleId,
                            CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                            IsDeleted = false
                        });
                    }
                }

                // -----------------------------
                // 5️ Guardar cambios y confirmar transacción
                // -----------------------------
                await _perfilRepository.UpdateAsync(perfilDb);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                // -----------------------------
                // 6️ Mapear a DTO para respuesta
                // -----------------------------
                return perfilDb.Adapt<PerfilDto>();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new CommandException("Error al actualizar el perfil y sus roles", ex);
            }
        }
    }
}
