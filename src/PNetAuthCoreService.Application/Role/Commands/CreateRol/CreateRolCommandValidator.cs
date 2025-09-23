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







