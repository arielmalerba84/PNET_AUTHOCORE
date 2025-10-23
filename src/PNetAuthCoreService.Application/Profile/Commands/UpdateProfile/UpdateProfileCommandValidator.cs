using FluentValidation;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.UpdateProfile
{
    public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IRolRepository _rolRepository;

        public UpdateProfileCommandValidator(
            IPerfilRepository perfilRepository,
            IRolRepository rolRepository)
        {
            _perfilRepository = perfilRepository;
            _rolRepository = rolRepository;

            // ----------------------------
            // ID
            // ----------------------------
            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo ID es obligatorio.")
                .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
                .MustAsync(ProfileExists).WithMessage(x => $"No se encontró un perfil con ID {x.Id}");

            // ----------------------------
            // NAME
            // ----------------------------
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El campo Name es obligatorio.")
                .MaximumLength(100).WithMessage("El campo Name no debe superar los 100 caracteres.")
                .MustAsync(async (command, name, cancellation) =>
                {
                    var existingPerfil = await _perfilRepository.GetOneAsync(r =>
                        r.Name.ToLower() == name.ToLower() && r.Id != command.Id);
                    return existingPerfil == null;
                })
                .WithMessage("Ya existe un perfil con ese nombre.");

            // ----------------------------
            // DESCRIPTION
            // ----------------------------
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("El campo Description es obligatorio.")
                .MaximumLength(100).WithMessage("El campo Description no debe superar los 100 caracteres.");

            // ----------------------------
            // PROFILE CODE
            // ----------------------------
            RuleFor(x => x.ProfileCode)
                .NotEmpty().WithMessage("El campo Code es obligatorio.")
                .MaximumLength(6).WithMessage("El campo Code no debe superar los 6 caracteres.");

            // ----------------------------
            // SYSTEM ID
            // ----------------------------
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El SystemId debe ser mayor a cero.");

            // ----------------------------
            // DATE FROM
            // ----------------------------
            RuleFor(x => x.DateFrom)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("El campo DateFrom es obligatorio.")
                .Must(date => date != default(DateTime))
                .WithMessage("El campo DateFrom no puede ser la fecha por defecto.");

            // ----------------------------
            // DATE TO
            // ----------------------------
            RuleFor(x => x.DateTo)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("El campo DateTo es obligatorio.")
                .Must(date => date.HasValue && date.Value != default(DateTime))
                .WithMessage("El campo DateTo no puede ser la fecha por defecto.")
                .Must(date => date.HasValue && date.Value >= DateTime.UtcNow.ToArgentinaTime().Date)
                .WithMessage($"El campo DateTo debe ser mayor o igual a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}.");

            // ----------------------------
            // RELACIÓN ENTRE FECHAS
            // ----------------------------
            RuleFor(x => x)
                .Must(x => x.DateTo.HasValue && x.DateFrom < x.DateTo.Value)
                .WithMessage("El campo DateFrom debe ser menor que DateTo.");

            // ----------------------------
            // ROLES (opcional)
            // ----------------------------
            When(x => x.Roles != null && x.Roles.Any(), () =>
            {
                // Duplicados
                RuleFor(x => x.Roles)
                    .Must(list => list.Distinct().Count() == list.Count)
                    .WithMessage("No se permiten RoleId duplicados dentro del mismo perfil.");

                // Validar existencia
                RuleForEach(x => x.Roles)
                    .MustAsync(async (roleId, cancellation) =>
                    {
                        var rol = await _rolRepository.GetByIdAsync(roleId);
                        return rol != null && !rol.IsDeleted;
                    })
                    .WithMessage((command, roleId) => $"El rol con ID {roleId} no existe o está eliminado.");
            });
        }

        private async Task<bool> ProfileExists(int id, CancellationToken token)
        {
            var perfil = await _perfilRepository.GetByIdAsNoTrackingAsync(id);
            return perfil != null && !perfil.IsDeleted;
        }
    }
}
