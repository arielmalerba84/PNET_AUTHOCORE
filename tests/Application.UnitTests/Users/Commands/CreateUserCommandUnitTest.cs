using FluentAssertions;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class CreateUserCommandUnitTest
    {
        private Mock<IUserRepository> _mockRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private CreateUserCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _handler = new CreateUserCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        }


        [Test]
        public async Task Handle_WithDefaultValues_ShouldCreateUserWithDefaults()
        {
            // Arrange
            var command = new CreateUserCommand
            { UserName = "JPerez", FullName = "Juan Perez", Email = "JPerez@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin" };


            _mockRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepository.Verify(x => x.AddAsync(It.Is<User>(s =>
                s.IsEnabled && !s.IsDeleted && s.UpdatedAt == null
            )), Times.Once);
        }

        [Test]
        public async Task Handle_WhenSaveFails_ShouldRollbackTransaction()
        {
            // Arrange
            var command = new CreateUserCommand
            { UserName = "JPerez", FullName = "Juan Perez", Email = "JPerez@Pnet.com.ar", IsInternal = true, UserStatesId = 1, Perfiles = "Admin" };

            _mockRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Database error");

            _mockUnitOfWork.Verify(x => x.BeginTransactionAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Never);
        }

       

      
    }
}
