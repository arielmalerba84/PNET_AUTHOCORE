using FluentValidation;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.CreateProfile
{
    public class CreateProfileCommandValidator : AbstractValidator<CreateProfileCommand>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IRolRepository _rolRepository;

        public CreateProfileCommandValidator(
            IPerfilRepository perfilRepository,
            IRolRepository rolRepository)
        {
            _perfilRepository = perfilRepository;
            _rolRepository = rolRepository;

            // Validación básica del perfil
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El campo Name es obligatorio.")
                .MaximumLength(100).WithMessage("El campo Name no debe superar los 100 caracteres.");

            RuleFor(x => x.ProfileCode)
                .NotEmpty().WithMessage("El campo Code es obligatorio.")
                .MaximumLength(6).WithMessage("El campo Code no debe superar los 6 caracteres.");

            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El PNetSystemId debe ser mayor a cero.");

            RuleFor(x => x.DateFrom)
                .NotEmpty().WithMessage("El campo DateFrom es obligatorio.")
                .Must(date => date != default(DateTime))
                .WithMessage("El campo DateFrom no puede ser la fecha por defecto.");

            RuleFor(x => x.DateTo)
                .NotEmpty().WithMessage("El campo DateTo es obligatorio.")
                .Must(date => date != default(DateTime))
                .WithMessage("El campo DateTo no puede ser la fecha por defecto.")
                .GreaterThanOrEqualTo(DateTime.UtcNow.ToArgentinaTime().Date)
                .WithMessage("El campo DateTo debe ser mayor o igual a la fecha actual.");

            RuleFor(x => x)
                .Must(x => x.DateTo != null && x.DateFrom < x.DateTo)
                .WithMessage("El campo DateFrom debe ser menor que DateTo.");

            // Validación de roles
            RuleFor(x => x.RoleIds)
                .NotEmpty().WithMessage("Debe asignarse al menos un rol al crear el perfil.")
                .Must(list => list.Distinct().Count() == list.Count)
                .WithMessage("No se permiten RoleId duplicados dentro del mismo request.");

            RuleForEach(x => x.RoleIds)
                .GreaterThan(0).WithMessage("RoleId debe ser mayor que 0.");

            // Validaciones complejas de roles: existencia y sistema
            RuleFor(x => x)
                .CustomAsync(async (command, context, cancellation) =>
                {
                    foreach (var roleId in command.RoleIds.Distinct())
                    {
                        var rol = await _rolRepository.GetByIdAsync(roleId);
                        if (rol == null || rol.IsDeleted)
                        {
                            context.AddFailure($"El rol {roleId} no existe o está eliminado.");
                            continue;
                        }

                        if (rol.PNetSystemId != command.PNetSystemId)
                        {
                            context.AddFailure($"El rol {roleId} no pertenece al mismo sistema que el perfil.");
                        }
                    }
                });
        }
    }
}
