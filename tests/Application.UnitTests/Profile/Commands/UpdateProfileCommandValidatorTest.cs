using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Commands.UpdateProfile;
using PNetAuthCoreService.Application.Role.Commands.UdpdateRol;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Profile.Commands
{
    [TestFixture]
    public class UpdateProfileCommandValidatorTest
    {
        private Mock<IPerfilRepository> _perfilRepositoryMock; 
        private UpdateProfileCommandValidator _validator;    // Instancia del validador que vamos a testear

       

        [SetUp]
        public void Setup()
        {
            _perfilRepositoryMock = new Mock<IPerfilRepository>();

            // Setup para GetByIdAsNoTrackingAsync con ID 1
            _perfilRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(1))
                .ReturnsAsync(new Perfil { Id = 1, Description = "Test" });

            _validator = new UpdateProfileCommandValidator(_perfilRepositoryMock.Object);
        }


        // Método auxiliar que genera un comando UpdateRolCommand válido para usar en tests
        private UpdateProfileCommand GetValidCommand() =>
            new UpdateProfileCommand
            {
                Id = 1,
                Name = "Nombre Valido",  

                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.AddDays(-10), // Fecha válida en el pasado
                DateTo = DateTime.UtcNow.AddDays(-1),   // Fecha válida pasada
               
            };

        [Test] // Test para validar que el campo Description no puede estar vacío
        public async Task Should_Have_Error_When_Description_Is_Empty()
        {
            var command = GetValidCommand();
            command.Description = ""; // Forzamos que la descripción esté vacía

            var result = await _validator.TestValidateAsync(command); // Validamos el comando

            // Verificamos que haya error de validación en Description con el mensaje correcto
            result.ShouldHaveValidationErrorFor(x => x.Description)
                  .WithErrorMessage("El campo Description es obligatorio.");
        }




        [Test] // Test para validar que un RolId que no existe genera error
        public async Task Should_Have_Error_When_RolId_Not_Exists()
        {
            var command = GetValidCommand();
            command.Id = 999; // Forzamos un RolId inexistente

            var result = await _validator.TestValidateAsync(command);

            // Debe generar error en RolId con mensaje esperado
            result.ShouldHaveValidationErrorFor(x => x.Id)
                  .WithErrorMessage($"No se encontró un perfil con ID {command.Id}");
        }

        [Test] // Test para validar que un comando completamente válido no genera errores
        public async Task Should_Not_Have_Any_Validation_Errors_When_Command_Is_Valid()
        {
            var command = GetValidCommand();

            var result = await _validator.TestValidateAsync(command);

            // No debe haber ningún error de validación
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}


