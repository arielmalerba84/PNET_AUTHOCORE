using FluentValidation;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        private readonly IPNetSystemRepository _pnetSystemRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        public LoginCommandValidator(IPNetSystemRepository pnetSystemRepository,
                                    IUserRepository userRepository,
                                    IUserPNetSystemRepository userPNetSystemRepository)
        {
            _pnetSystemRepository = pnetSystemRepository;
            _userRepository = userRepository;
            _userPNetSystemRepository = userPNetSystemRepository;

            // EMAIL: obligatorio y formato válido y que el usuario exista en el sistema
            RuleFor(x => x.email)
                .NotEmpty().WithMessage("El email es obligatorio.")
                .EmailAddress().WithMessage("El email no tiene un formato válido.")
                .MustAsync(UserExits).WithMessage("El usuario no existe en nuestros registros");


             RuleFor(x => x)
                 .MustAsync(UserPNetSystemsExits)
                 .WithMessage("El usuario no pertenece al sistema seleccionado");

            // PASSWORD: obligatorio
            RuleFor(x => x.password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.");

            //Validamos el formato y que exista en la DB el sistema
            RuleFor(x => x.systemcode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El campo pnetSystemid es obligatorio")
                .MaximumLength(10).WithMessage("el codigo no debe tener mas de 10 caracteres")
                .MustAsync(SystemlExists)
                .WithMessage("El sistema seleccionado no se encuentra en nuestros registros");
           
           
            // APP NAME: opcional, pero si se requiere, por ejemplo longitud máxima
            //RuleFor(x => x.app_name)
            //     .NotEmpty().WithMessage("El appname es obligatorio.")
            //    .MaximumLength(50).WithMessage("El nombre de la aplicación no puede exceder los 50 caracteres.");
        }
        private async Task<bool> UserPNetSystemsExits(LoginCommand command, CancellationToken token)
        {
            var user = await _userRepository.GetOneAsync(u => u.Email == command.email);
            if (user == null) return false;

            var system = await _pnetSystemRepository.GetOneAsync(s => s.SystemCode == command.systemcode);
            if (system == null) return false;

            var userSystem = await _userPNetSystemRepository.GetOneAsync(us =>
                us.UserPnetSystem!.UserId == user.Id &&
                us.UserPnetSystem.PNetSystem!.SystemCode == command.systemcode);

            return userSystem != null;
        }


        private async Task<bool> UserExits(string email, CancellationToken token)
        {
           var user = await _userRepository.GetOneAsync(u => u.Email == email); 

            return user != null;    
        }

        private async Task<bool> SystemlExists(string systemcode, CancellationToken token)
        {
            var system = await _pnetSystemRepository.GetOneAsync( s => s.SystemCode ==systemcode);

            return system != null;
        }
    }
}
