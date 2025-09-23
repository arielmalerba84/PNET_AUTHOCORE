using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNet.Framework.Helpers.Utilities;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Profile.Commands
{
    [TestFixture]
    public class CreateProfileCommandValidatorTest
    {
    private CreateProfileCommandValidator _validator;
        private Mock<IPerfilRepository> _perfilRepositoryMock;
        private Mock<IPNetSystemRepository> _pnetSystemRepositoryMock;

        [SetUp]
    public void Setup()
    {
            _perfilRepositoryMock = new Mock<IPerfilRepository>();
            _pnetSystemRepositoryMock = new Mock<IPNetSystemRepository>();

            _validator = new CreateProfileCommandValidator(
                _perfilRepositoryMock.Object,
                _pnetSystemRepositoryMock.Object
            );
        }

    [Test]
    public async Task Should_Have_Error_When_Name_Is_Empty()
    {
        var command = new CreateProfileCommand
        {
            Name = "",
            Description = "Test",
            PNetSystemId = 1,
            DateFrom = DateTime.UtcNow,
        
        };

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name)
              .WithErrorMessage("El campo Name es obligatorio.");
    }

    [Test]
    public async Task Should_Have_Error_When_Name_Exceeds_Max_Length()
    {
        var command = new CreateProfileCommand
        {
            Name = new string('a', 101), // más de 100 caracteres
            Description = "Test",
            PNetSystemId = 1,
            DateFrom = DateTime.UtcNow,
         
        };

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name)
              .WithErrorMessage("El campo Name no debe superar los 100 caracteres.");
    }

    [Test]
    public async Task Should_Have_Error_When_Description_Is_Empty()
    {
        var command = new CreateProfileCommand
        {
            Name = "Nombre válido",
            Description = "",
            PNetSystemId = 1,
            DateFrom = DateTime.UtcNow,
      
        };

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
              .WithErrorMessage("El campo Description es obligatorio.");
    }

    [Test]
    public async Task Should_Have_Error_When_Description_Exceeds_Max_Length()
    {
        var command = new CreateProfileCommand
        {
            Name = "Nombre válido",
            Description = new string('b', 101),
            PNetSystemId = 1,
            DateFrom = DateTime.UtcNow,
         
        };

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
              .WithErrorMessage("El campo Description no debe superar los 100 caracteres.");
    }

    [Test]
    public async Task Should_Have_Error_When_Name_Already_Exists()
    {
        var duplicateName = "Existente";

        _perfilRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
            .ReturnsAsync(new Perfil{ Name = duplicateName });

        var command = new CreateProfileCommand
        {
            Name = duplicateName,
            Description = "desc",
            PNetSystemId = 1,
            DateFrom = DateTime.UtcNow,
         
        };

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name)
              .WithErrorMessage("Ya existe un perfil con ese nombre.");
    }

    [Test]
    public async Task Should_Have_Error_When_SystemId_Is_Zero()
    {
        var command = new CreateProfileCommand
        {
            Name = "Nombre válido",
            Description = "Descripción válida",
            PNetSystemId = 0,
            DateFrom = DateTime.UtcNow,
          
        };

        var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(x => x.PNetSystemId)
          .WithErrorMessage("El PNetSystemId debe ser mayor a cero.");

        }

        [Test]
    public async Task Should_Have_Error_When_DateFrom_Is_Default()
    {
        var command = new CreateProfileCommand
        {
            Name = "Nombre válido",
            Description = "Descripción válida",
            PNetSystemId = 1,
            DateFrom = default,
          
        };

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.DateFrom)
              .WithErrorMessage("El campo DateFrom no puede ser la fecha por defecto.");
    }

    //[Test]
    //public async Task Should_Have_Error_When_DateFrom_Is_In_Future()
    //{
    //    var command = new CreateProfileCommand
    //    {
    //        Name = "Nombre válido",
    //        Description = "Descripción válida",
    //        PNetSystemId = 1,
    //        DateFrom = DateTime.UtcNow.AddDays(5), // fecha en el futuro
    //        CreatedAt = DateTime.UtcNow,
    //        IsEnabled = true,
    //        IsDeleted = false
    //    };

    //    var result = await _validator.TestValidateAsync(command);

    //    result.ShouldHaveValidationErrorFor(x => x.DateFrom)
    //          .WithErrorMessage($"El campo DateFrom no puede ser una fecha posterior a la fecha actual {DateTime.UtcNow:dd/MM/yyyy}");
    //}

 



        [Test]
        public async Task Should_Not_Have_Error_When_Command_Is_Valid()
        {
            _perfilRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync((Perfil)null!); // No hay duplicado

            _pnetSystemRepositoryMock
                .Setup(r => r.ExistsAsync(It.IsAny<int>()))
                .ReturnsAsync(true); // El SystemId existe

            var now = DateTime.UtcNow.ToArgentinaTime();

            var command = new CreateProfileCommand
            {
                Name = "Nuevo Rol",
                Description = "Descripción válida",
                PNetSystemId = 1,
                DateFrom = now.AddSeconds(-1),
     
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }



    }
}
