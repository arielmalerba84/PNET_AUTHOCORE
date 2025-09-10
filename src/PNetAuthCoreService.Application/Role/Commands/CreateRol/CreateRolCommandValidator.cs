using FluentValidation;
using PNetAuthCoreService.Application.Role.Commands.CreateRol;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PNet.Framework.Helpers.Utilities;


public class CreateRolCommandValidator : AbstractValidator<CreateRolCommand>
{
    private readonly IRolRepository _rolRepository;
    public CreateRolCommandValidator(IRolRepository rolRepository)
    {
        _rolRepository = rolRepository;
        //Name
        RuleFor(x => x.Name)
           .NotEmpty().WithMessage("El campo Name es obligatorio.")
           .MaximumLength(100).WithMessage("El campo Name no debe superar los 100 caracteres.")
           .MustAsync(async (command, name, cancellation) =>
              {
                  var existingRol = await _rolRepository.GetOneAsync(r => r.Name.ToLower() == name.ToLower());
                  return existingRol == null;
              })
                .WithMessage("Ya existe un rol con ese nombre.");


        //Code
        RuleFor(x => x.Code)
        .NotEmpty().WithMessage("El campo Code es obligatorio.")
        .MaximumLength(6).WithMessage("El campo Code no debe superar los 6 caracteres.");


        //Description
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("El campo Description es obligatorio.")
            .MaximumLength(100).WithMessage("El campo Description no debe superar los 100 caracteres.");

        //SytemId
        RuleFor(x => x.PNetSystemId)
            .GreaterThan(0).WithMessage("El SystemId debe ser mayor a cero.");

        //DateFrom
        RuleFor(x => x.DateFrom)
             .Cascade(CascadeMode.Stop) // Si falla la primera regla no ejecuta las siguientes para optimizar
             .Must(date => date != default(DateTime)) // Valida que no sea la fecha por defecto 01/01/0001
                 .WithMessage("El campo DateFrom es obligatorio y no puede ser la fecha por defecto.")
             .LessThanOrEqualTo(DateTime.UtcNow.ToArgentinaTime()) // Valida que no sea posterior a la fecha actual UTC
                 .WithMessage($"El campo DateFrom no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}");

        //CreatedAt
        RuleFor(x => x.CreatedAt)
            .Cascade(CascadeMode.Stop)
            .Must(date => date != default(DateTime)) // No puede ser la fecha por defecto 01/01/0001
                .WithMessage("El campo CreatedAt es obligatorio y no puede ser la fecha por defecto.")
            .LessThanOrEqualTo(DateTime.UtcNow.ToArgentinaTime()) // No puede ser posterior a la fecha actual UTC
                .WithMessage($"El campo CreatedAt no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}");

        //IsEnabled
        RuleFor(x => x.IsEnabled)
            .Equal(true).WithMessage("El campo IsEnabled debe ser true.");

        //Is Deleted
        RuleFor(x => x.IsDeleted)
            .Equal(false).WithMessage("El campo IsDeleted debe ser false.");

    }
}







