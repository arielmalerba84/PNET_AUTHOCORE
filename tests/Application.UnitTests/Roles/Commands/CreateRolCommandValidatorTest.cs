using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Role.Commands.CreateRol;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using PNet.Framework.Helpers.Utilities;

namespace PNetauthCoreService.Application.UnitTests.Roles.Commands
{
    [TestFixture]
    public class CreateRolCommandValidatorTests
    {
        private CreateRolCommandValidator _validator;
        private Mock<IRolRepository> _rolRepositoryMock;

        [SetUp]
        public void Setup()
        {
            _rolRepositoryMock = new Mock<IRolRepository>();
            _validator = new CreateRolCommandValidator(_rolRepositoryMock.Object);
        }

        [Test]
        public async Task Should_Have_Error_When_Name_Is_Empty()
        {
            var command = new CreateRolCommand
            {
                Name = "",
                Description = "Test",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El campo Name es obligatorio.");
        }

        [Test]
        public async Task Should_Have_Error_When_Name_Exceeds_Max_Length()
        {
            var command = new CreateRolCommand
            {
                Name = new string('a', 101), // más de 100 caracteres
                Description = "Test",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El campo Name no debe superar los 100 caracteres.");
        }

        [Test]
        public async Task Should_Have_Error_When_Description_Is_Empty()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.Description)
                  .WithErrorMessage("El campo Description es obligatorio.");
        }

        [Test]
        public async Task Should_Have_Error_When_Description_Exceeds_Max_Length()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = new string('b', 101),
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.Description)
                  .WithErrorMessage("El campo Description no debe superar los 100 caracteres.");
        }

        [Test]
        public async Task Should_Have_Error_When_Name_Already_Exists()
        {
            var duplicateName = "Existente";

            _rolRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Rol, bool>>>()))
                .ReturnsAsync(new Rol { Name = duplicateName });

            var command = new CreateRolCommand
            {
                Name = duplicateName,
                Description = "desc",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Ya existe un rol con ese nombre.");
        }

        [Test]
        public async Task Should_Have_Error_When_SystemId_Is_Zero()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 0,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.PNetSystemId)
                  .WithErrorMessage("El SystemId debe ser mayor a cero.");
        }

        [Test]
        public async Task Should_Have_Error_When_DateFrom_Is_Default()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = default,
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.DateFrom)
                  .WithErrorMessage("El campo DateFrom es obligatorio y no puede ser la fecha por defecto.");
        }

        [Test]
        public async Task Should_Have_Error_When_DateFrom_Is_In_Future()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime().AddMinutes(5), // fecha en el futuro
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.DateFrom)
                  .WithErrorMessage($"El campo DateFrom no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}");
        }

        [Test]
        public async Task Should_Have_Error_When_CreatedAt_Is_Default()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = default,
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.CreatedAt)
                  .WithErrorMessage("El campo CreatedAt es obligatorio y no puede ser la fecha por defecto.");
        }

        [Test]
        public async Task Should_Have_Error_When_CreatedAt_Is_In_Future()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime().AddMinutes(10), // fecha futura
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.CreatedAt)
                  .WithErrorMessage($"El campo CreatedAt no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow.ToArgentinaTime():dd/MM/yyyy}");
        }

        [Test]
        public async Task Should_Have_Error_When_IsEnabled_Is_False()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = false,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.IsEnabled)
                  .WithErrorMessage("El campo IsEnabled debe ser true.");
        }

        [Test]
        public async Task Should_Have_Error_When_IsDeleted_Is_True()
        {
            var command = new CreateRolCommand
            {
                Name = "Nombre válido",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = DateTime.UtcNow.ToArgentinaTime(),
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = true,
                IsDeleted = true
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.IsDeleted)
                  .WithErrorMessage("El campo IsDeleted debe ser false.");
        }

        [Test]
        public async Task Should_Not_Have_Error_When_Command_Is_Valid()
        {
            _rolRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Rol, bool>>>()))
                .ReturnsAsync((Rol)null!); // No hay duplicado

            var now = DateTime.UtcNow.ToArgentinaTime();

            var command = new CreateRolCommand
            {
                Name = "Nuevo Rol",
                Description = "Descripción válida",
                PNetSystemId = 1,
                Code = "ROL001",
                DateFrom = now.AddSeconds(-1),  // un segundo antes
                CreatedAt = now.AddSeconds(-1), // un segundo antes
                IsEnabled = true,
                IsDeleted = false
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }


    }
}
