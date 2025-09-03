using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Repositories;
using PNetAuthCoreService.Application.Role.Commands.UdpdateRol;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Roles.Commands
{
    [TestFixture] 
    public class UpdateRolCommandValidatorTests
    {
        private Mock<IRolRepository> _rolRepositoryMock; // Mock del repositorio IRolRepository
        private UpdateRolCommandValidator _validator;    // Instancia del validador que vamos a testear

        [SetUp] 
        public void Setup()
        {
            _rolRepositoryMock = new Mock<IRolRepository>();


            // Setup del mock para el método GetOneAsync, que recibe una expresión y devuelve un Rol
            _rolRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Rol, bool>>>()))
                .ReturnsAsync((Expression<Func<Rol, bool>> predicate) =>
                {
                    // Compilamos la expresión para poder evaluarla sobre instancias de Rol
                    var compiled = predicate.Compile();

                    // Si la expresión coincide con un Rol con RoleId=1 y Name="Actual", devolvemos ese objeto Rol
                    if (compiled(new Rol { Id = 1, Name = "Actual" }))
                        return new Rol { Id = 1, Name = "Actual" };

                    // Si la expresión coincide con un Rol con RoleId=2 y Name="Duplicado", devolvemos ese objeto Rol
                    if (compiled(new Rol { Id = 2, Name = "Duplicado" }))
                        return new Rol { Id = 2, Name = "Duplicado" };

                    // Si no coincide con ningún caso, devolvemos null (no existe ese rol)
                    return null;
                });

            // Setup para GetByIdAsync cuando se consulta por RoleId=1, devuelve un rol válido
            _rolRepositoryMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Rol { Id = 1, Name = "Actual" });

            // Setup para GetByIdAsync con cualquier id distinto de 1, devuelve null (no existe)
            _rolRepositoryMock.Setup(r => r.GetByIdAsync(It.Is<int>(id => id != 1)))
               .ReturnsAsync((Rol?)null);

            // Creamos la instancia del validador pasando el mock como dependencia
            _validator = new UpdateRolCommandValidator(_rolRepositoryMock.Object);
        }

        // Método auxiliar que genera un comando UpdateRolCommand válido para usar en tests
        private UpdateRolCommand GetValidCommand() =>
            new UpdateRolCommand
            {
                Id = 1,
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                Code = "Code01",
                //IsEnabled = true,
                //IsDeleted = false,
                //DateFrom = DateTime.UtcNow.AddDays(-1),   // Fecha válida pasada
                DateTo = DateTime.UtcNow.AddDays(-1)   // Fecha válida pasada
            };

        [Test] // Test para validar que el campo Name no puede estar vacío
        public async Task Should_Have_Error_When_Name_Is_Empty()
        {
            var command = GetValidCommand();
            command.Name = ""; // Forzamos que el nombre esté vacío

            var result = await _validator.TestValidateAsync(command); // Validamos el comando

            // Verificamos que haya error de validación en Name con el mensaje esperado
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El campo Name es obligatorio.");
        }
      

        [Test] // Test para validar que un nombre único no genera error
        public async Task Should_Not_Have_Error_When_Name_Is_Unique()
        {
            var command = GetValidCommand();
            command.Name = "Unico"; // Nombre único para test

            var result = await _validator.TestValidateAsync(command);

            // No debe haber error en el campo Name
            result.ShouldNotHaveValidationErrorFor(x => x.Name);
        }

        [Test] // Test para validar que un RolId que no existe genera error
        public async Task Should_Have_Error_When_RolId_Not_Exists()
        {
            var command = GetValidCommand();
            command.Id = 999; // Forzamos un RolId inexistente

            var result = await _validator.TestValidateAsync(command);

            // Debe generar error en RolId con mensaje esperado
            result.ShouldHaveValidationErrorFor(x => x.Id)
                  .WithErrorMessage("No se encontró un rol con ID 999");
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

