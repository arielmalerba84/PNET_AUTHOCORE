using FluentValidation;
using MediatR;

namespace PNetAuthCoreService.Application.AuthCore.Commands.CreateProcess;

public class CreateProcessItemCommandValidator : AbstractValidator<CreateProcessItemCommand>
{
    public CreateProcessItemCommandValidator()
    {
        RuleFor(x => x.Id)
           .NotEmpty().WithMessage("El campo ID es obligatorio")
          .GreaterThan(0).WithMessage("El ID debe ser mayor a cero.")
          .Must(ExistId).WithMessage(x => $"El ID no existe en la base de datos");
    }

    private static bool ExistId(int id)
    {
        if (id == 0) return true;

        /// var result = _repo.GetById(request.Id).GetAwaiter().GetResult();
        ////return result != null;

        return false;
    }

}
