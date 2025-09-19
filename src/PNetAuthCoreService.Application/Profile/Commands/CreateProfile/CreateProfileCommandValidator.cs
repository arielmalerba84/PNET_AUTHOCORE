using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Commands.CreateProfile
{
    public class CreateProfileCommandValidator : AbstractValidator<CreateProfileCommand>    
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IPNetSystemRepository _pnetSystemRepository;

        public CreateProfileCommandValidator(IPerfilRepository perfilRepository, IPNetSystemRepository pnetSystemRepository)
        {
            _perfilRepository = perfilRepository;
            _pnetSystemRepository = pnetSystemRepository;

            //Name
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("El campo Name es obligatorio.")
               .MaximumLength(100).WithMessage("El campo Name no debe superar los 100 caracteres.")
               .MustAsync(async (command, name, cancellation) =>
               {
                   var existingPerfil = await _perfilRepository.GetOneAsync(r => r.Name.ToLower() == name.ToLower());
                   return existingPerfil == null;
               })
                 .WithMessage("Ya existe un perfil con ese nombre.");


            //Description
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("El campo Description es obligatorio.")
                .MaximumLength(100).WithMessage("El campo Description no debe superar los 100 caracteres.");

            //Code
            RuleFor(x => x.ProfileCode)
            .NotEmpty().WithMessage("El campo Code es obligatorio.")
            .MaximumLength(6).WithMessage("El campo Code no debe superar los 6 caracteres.");

            //SytemId
            RuleFor(x => x.PNetSystemId)
                 .GreaterThan(0).WithMessage("El PNetSystemId debe ser mayor a cero.")
                 .MustAsync(async (systemId, cancellation) =>
                 {
                     return await _pnetSystemRepository.ExistsAsync(systemId);
                 })
                 .WithMessage("El SystemId proporcionado no existe en la base de datos.");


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

        
    }
}
