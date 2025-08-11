using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        /* public string UserName { get; set; } = string.Empty;//100

        public string Email { get; set; } = string.Empty;//150
        public string FullName { get; set; } = string.Empty;//250

        public string Perfiles { get; set; } = string.Empty;//500
        public bool IsInternal { get; set; }

        public int UserStatesId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsDeleted { get; set; } = false;*/

        private readonly IUserRepository _userRepository;

        public CreateUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.UserName)
         .NotEmpty().WithMessage("El nombre es obligatorio")
               .MaximumLength(100).WithMessage("El nombre no debe tener mas de 100 caracteres")
             .MustAsync(async (command, name, cancellation) =>
             {
                 var existingUser = await _userRepository.GetOneAsync(r => r.UserName.ToLower() == name.ToLower());
                 return existingUser == null;
             }).WithMessage("Ya existe un Usuario con ese nombre.");

            RuleFor(x => x.Email)
      .NotEmpty().WithMessage("El Email es obligatorio")
            .MaximumLength(100).WithMessage("El Email no debe tener mas de 150 caracteres")
          .MustAsync(async (command, Email, cancellation) =>
          {
              var existingUser = await _userRepository.GetOneAsync(r => r.Email.ToLower() == Email.ToLower());
              return existingUser == null;
          }).WithMessage("Ya existe un Usuario con ese Email.");

            RuleFor(x => x.FullName)
      .NotEmpty().WithMessage("El FullName es obligatorio")
            .MaximumLength(250).WithMessage("El FullName no debe tener mas de 100 caracteres");

            //RuleFor(x => x.IsEnabled)
            //.NotNull().WithMessage("El estado es obligatorio")
            //.Equal(true).WithMessage("El sistema debe estar habilitado");

            //RuleFor(x => x.IsDeleted)
            // .NotNull().WithMessage("El estado es obligatorio")
            // .Equal(false).WithMessage("El sistema debe estar habilitado");


            //RuleFor(x => x.CreatedAt)
            //    .Cascade(CascadeMode.Stop)
            //    .Must(date => date != default(DateTime)) // No puede ser la fecha por defecto 01/01/0001
            //        .WithMessage("El campo CreatedAt es obligatorio y no puede ser la fecha por defecto.");
                
            //      RuleFor(x => x.Perfiles)
            //.NotEmpty().WithMessage("El nombre es obligatorio")
            //      .MaximumLength(100).WithMessage("El Perfiles no debe tener mas de 100 caracteres")

        }
    }
}
