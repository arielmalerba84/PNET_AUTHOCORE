using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Login
{
    public record LoginCommand : IRequest<ResultResponse<LoginResponseDto>>
    {

        //public string app_name { get; init; } = string.Empty;
        public string systemcode { get; set; } = string.Empty;
        public string email { get; init; } = string.Empty;
        public string password { get; init; } = string.Empty;
    }


    public class LoginCommandRequest : IRequestHandler<LoginCommand,ResultResponse<LoginResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IUserPermissionService _userPermissionService;
        private readonly IJwtService _jwtService; 
        private readonly IUserRepository _userRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;
        private readonly IPNetSystemRepository _pNetSystemRepository;

        public LoginCommandRequest(ISecmanApiClient secmanApiClient,
                                   IUserPermissionService userPermissionService,
                                   IUserRepository userRepository,
                                   IUserPNetSystemRepository userPNetSystemRepository,
                                   IPNetSystemRepository pNetSystemRepository,
                                   IJwtService jwtService)
        {
            _secmanApiClient = secmanApiClient;
            _userPermissionService = userPermissionService;
            _userRepository = userRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
            _pNetSystemRepository = pNetSystemRepository;
            _jwtService = jwtService;   
        }

        public async Task<ResultResponse<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {

            var pnsystem =await _pNetSystemRepository.GetOneAsync(x => x.SystemCode == request.systemcode);
            //validamos la autenticacion por secman
            var loginSecmanResponse = await _secmanApiClient.LoginAsync(request);

            //buscamos los permisos de pantalla con la data de secman
            List<string> permissions = await _userPermissionService.GetUserPermissionsByEmailAsync(loginSecmanResponse.Data.email, request.systemcode);

            //buscamos el userId para generar el token
            var userDb = await _userRepository.GetOneAsync(u => u.Email == loginSecmanResponse.Data.email);

            //nombre de los perfiles para el token
            var perfiles = await _userPNetSystemRepository.GetProfileNameByUserIdAsync(userDb!.Id, pnsystem!.Id);

            //data secman, user y permisos como data para generar el token
            var token = _jwtService.GenerateJwtToken(loginSecmanResponse.Data, permissions,userDb!,perfiles);

            return new LoginResponseDto
            {
                Email = loginSecmanResponse.Data.email,
                FullName = loginSecmanResponse.Data.fullname,
                Perfiles = (List<string>)perfiles,
                Permissions = permissions,
                Token = token,
            };
           
        }
    }


}
