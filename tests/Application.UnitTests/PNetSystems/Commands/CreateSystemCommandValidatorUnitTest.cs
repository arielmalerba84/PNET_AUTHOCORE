using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Commands.CreateSystem;
using PNetAuthCoreService.Domain.Entities;
using PNet.Framework.Helpers.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Commands
{
    [TestFixture]
    public class CreateSystemCommandValidatorUnitTest 
  
    {
        private Mock<IPNetSystemRepository> _mockRepository;
        private CreateSystemCommandValidator _validator;
        private List<PNetSystem> _testSystems;

        [SetUp]
        public void Setup()
        {
            _testSystems = new List<PNetSystem>
        {
            new PNetSystem { Id = 1, Name = "Existing System", IsEnabled = true, IsDeleted = false }
        };

            _mockRepository = new Mock<IPNetSystemRepository>();
            _validator = new CreateSystemCommandValidator(_mockRepository.Object);
        }

        [Test]
        public async Task Validate_WhenSystemIsNotEnabled_ShouldFail()
        {
            // Arrange
            var command = new CreateSystemCommand
            {
                Name = "New System",
                CreatedAt = DateTime.UtcNow.ToArgentinaTime(),
                IsEnabled = false,
                IsDeleted = false
            };

            // Act
            var result = await _validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El sistema debe estar habilitado");
        }

        [Test]
        public async Task  Validate_WhenSystemIsDeleted_ShouldFailAsync()
        {
            // Arrange
            var command = new CreateSystemCommand
            {
                Name = "New System",
                CreatedAt = DateTime.Now,
                IsEnabled = true,
                IsDeleted = true
            };

            // Act
            var result = await _validator!.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El sistema debe estar habilitado");
        }

        [Test]
        public async Task Validate_WhenNameExists_ShouldFail()
        {
            // Arrange
            var command = new CreateSystemCommand
            {
                Name = "Existing System", // Nombre que ya existe             
                IsEnabled = true,
                IsDeleted = false
            };

            //_mockRepository.Setup(x => x.GetExistingAsync(It.IsAny<bool>()))
            //    .ReturnsAsync(_testSystems.Where(s => !s.IsDeleted).ToList());

            _mockRepository.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
              .ReturnsAsync(new PNetSystem { Name = "Existing System" });


            // Act
            var result = await _validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Ya existe Sistema con ese nombre");
        }

        [Test]
        public async Task Validate_WhenValidCommand_ShouldPass()
        {
            // Arrange
            var command = new CreateSystemCommand
            {
                Name = "New Valid System",
                SystemCode = "Code1",
              //  SystemXApiKey = "sdhksdjks",
                IsEnabled = true,
                IsDeleted = false
            };

            _mockRepository.Setup(x => x.GetExistingAsync(It.IsAny<bool>()))
                .ReturnsAsync(new List<PNetSystem>());

            // Act
            var result = await _validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeTrue();
        }
    }
}
