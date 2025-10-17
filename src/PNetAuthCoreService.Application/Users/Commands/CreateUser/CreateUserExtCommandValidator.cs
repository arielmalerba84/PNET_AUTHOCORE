using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Commands.CreateUser
{
    public class CreateUserExtCommandValidator : AbstractValidator<CreateExternalUserCommand>
    {                                                              

        private readonly IRegistrationService _registrationService;
    

        private readonly IUserRepository _userRepository;
        private readonly IPNetSystemRepository _netSystemRepository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        private readonly IUserPNetSystemProfileRepository _userPNetSystemProfileRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<CreateExternalUserCommandHandler> _logger;
        private readonly ISecmanApiClient _secmanApiClient;


        public CreateUserExtCommandValidator(

        IUserRepository userRepository,
           IUnitOfWork unitOfWork,
           ISecmanApiClient secmanApiClient,
           ILogger<CreateExternalUserCommandHandler> logger,
           IPNetSystemRepository netSystemRepository,
           IPerfilRepository perfilRepository,
           IUserPNetSystemRepository userPNetSystemRepository,
           IUserPNetSystemProfileRepository userPNetSystemProfileRepository, IRegistrationService registrationService)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _secmanApiClient = secmanApiClient;
            _logger = logger;
            _netSystemRepository = netSystemRepository;
            _perfilRepository = perfilRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
            _userPNetSystemProfileRepository = userPNetSystemProfileRepository;
            _registrationService = registrationService;




            RuleFor(x => x.Request.Email)
              .NotEmpty().WithMessage("El email es obligatorio")
              .EmailAddress().WithMessage("El email no tiene formato valido");
              //.MustAsync(async (email, cancellation) => await EmailExists(email)).WithMessage("Ese email ya esta registrado");

            RuleFor(x => x.Request.SystemCode)
               .NotEmpty().WithMessage("El SystemCode es obligatorio")
               .MustAsync(async (systemcode, cancellation) => await SystemExists(systemcode)).WithMessage("El sistema no existe");

            RuleFor(x => x.Request.ProfileCode)
              .NotEmpty().WithMessage("El ProfileCode es obligatorio")
              .MustAsync(async (profilecode, cancellation) => await ProfileExists(profilecode)).WithMessage("El perfil no existe"); // Corregir mensaje

            //RuleFor(x => x)
            //    .MustAsync(Existusername).WithMessage("Ese username ya esta registrado"); // Descomentada y corregida
        }

        private async Task<bool> Existusername(CreateExternalUserCommand command, CancellationToken token)
        {
            var username = command.Request.Email.Split('@')[0];
            var existingUserName = await _userRepository.GetOneAsync(r => r.UserName.ToLower() == username.ToLower());
            // Devuelve true si el username NO existe (éxito de validación), false si existe (fallo)
            return existingUserName == null;
        }

        private async Task<bool> SystemExists(string systemcode)
        {
            var system = await _netSystemRepository.GetOneAsync(s => s.SystemCode.ToLower() == systemcode.ToLower() && !s.IsDeleted);
            return system != null; // true si existe y no está eliminado
        }

        private async Task<bool> EmailExists(string email)
        {
            var existingUserEmail = await _userRepository.GetOneAsync(r => r.Email.ToLower() == email.ToLower());
            // Devuelve true si el email NO existe (éxito de validación), false si existe (fallo)
            return existingUserEmail == null;
        }

        private async Task<bool> ProfileExists(string profilecode)
        {
            var existingProfile = await _perfilRepository.GetOneAsync(s => s.ProfileCode.ToLower() == profilecode.ToLower() && !s.IsDeleted);
            return existingProfile != null; // true si existe y no está eliminado
        }





    }
}
