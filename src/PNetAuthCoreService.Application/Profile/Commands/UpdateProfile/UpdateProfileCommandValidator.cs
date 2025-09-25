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


            //Descripcion
            RuleFor(x => x.Description)

            .NotEmpty().WithMessage("El campo Description es obligatorio.")

            .MaximumLength(100).WithMessage("El campo Description no debe superar los 100 caracteres.");


            //Code
            RuleFor(x => x.ProfileCode)
            .NotEmpty().WithMessage("El campo Code es obligatorio.")
            .MaximumLength(6).WithMessage("El campo Code no debe superar los 6 caracteres.");

            //SytemId
            RuleFor(x => x.PNetSystemId)
                .GreaterThan(0).WithMessage("El SystemId debe ser mayor a cero.");

            /// DateFrom
            RuleFor(x => x.DateFrom)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("El campo DateFrom es obligatorio.")
                .Must(date => date != default(DateTime))
                    .WithMessage("El campo DateFrom no puede ser la fecha por defecto.");

            // DateTo
            RuleFor(x => x.DateTo)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("El campo DateTo es obligatorio.")
                .Must(date => date != default(DateTime))
                    .WithMessage("El campo DateTo no puede ser la fecha por defecto.")
                .GreaterThanOrEqualTo(DateTime.UtcNow.ToArgentinaTime().Date)
                    .WithMessage($"El campo DateTo debe ser mayor o igual a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}");

            // Relación DateFrom < DateTo
            RuleFor(x => x)
                .Must(x => x.DateTo != null && x.DateFrom < x.DateTo)
                .WithMessage("El campo DateFrom debe ser menor que DateTo.");


        }

        private async Task<bool> ProfileExists(int  Id, CancellationToken token)
        {
            var rol = await _perfilRepository.GetByIdAsNoTrackingAsync(Id);
            return rol != null;
        }
    }
}
