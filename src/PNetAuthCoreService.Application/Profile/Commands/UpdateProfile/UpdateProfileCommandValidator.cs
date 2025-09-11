using FluentValidation;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.UpdateProfile
{
    public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>    
    {
        private readonly IPerfilRepository _perfilRepository;

        public UpdateProfileCommandValidator(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;

            //ID
            RuleFor(x => x.Id)
           .Cascade(CascadeMode.Stop)
           .NotEmpty().WithMessage("El campo ID es obligatorio.")
           .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
           .MustAsync(ProfileExists).WithMessage(x => $"No se encontró un perfil con ID {x.Id}");

            //Name
            //Valido que no se repita el nombre, excluyendo el id que estoy editando 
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

            //DateFrom
            RuleFor(x => x.DateFrom)
                  .Cascade(CascadeMode.Stop) // Si falla la primera regla no ejecuta las siguientes para optimizar
                  .Must(date => date != default(DateTime)) // Valida que no sea la fecha por defecto 01/01/0001
                      .WithMessage("El campo DateFrom es obligatorio y no puede ser la fecha por defecto.")
                  .LessThanOrEqualTo(DateTime.UtcNow.ToArgentinaTime()) // Valida que no sea posterior a la fecha actual UTC
                      .WithMessage($"El campo DateFrom no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}");

            //Descripcion
            RuleFor(x => x.Description)

            .NotEmpty().WithMessage("El campo Description es obligatorio.")

            .MaximumLength(100).WithMessage("El campo Description no debe superar los 100 caracteres.");

            //SytemId
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El SystemId debe ser mayor a cero.");

            //Activo
            /* RuleFor(x => x.IsEnabled)

             .NotNull().WithMessage("El campo IsEnabled es obligatorio.")

             .Must(value => value == true || value == false)

             .WithMessage("El campo IsEnabled debe ser un valor booleano válido (true o false).");

             //Eliminado
             RuleFor(x => x.IsDeleted)

             .NotNull().WithMessage("El campo IsDeleted es obligatorio.")

             .Must(value => value == true || value == false)

             .WithMessage("El campo IsDeleted debe ser un valor booleano válido (true o false).");

             //UpdateAt
             RuleFor(x => x.UpdateAt)
                 .Cascade(CascadeMode.Stop)
                 .Must(date => date != default(DateTime)) // No puede ser la fecha por defecto 01/01/0001
                     .WithMessage("El campo UpdateAt es obligatorio y no puede ser la fecha por defecto.")
                 .LessThanOrEqualTo(DateTime.UtcNow) // No puede ser posterior a la fecha actual UTC
                     .WithMessage($"El campo UpdateAt no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow:dd/MM/yyyy}");

             */


        }

        private async Task<bool> ProfileExists(int  Id, CancellationToken token)
        {
            var rol = await _perfilRepository.GetByIdAsNoTrackingAsync(Id);
            return rol != null;
        }
    }
}
