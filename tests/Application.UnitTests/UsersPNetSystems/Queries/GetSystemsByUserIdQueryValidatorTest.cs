using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserPNetSystems.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.UsersPNetSystems.Queries
{
    [TestFixture]
    public class GetSystemsByUserIdQueryValidatorTest
    {
        private Mock<IPnetSystemRepository> _mockRepo;
        private GetSystemsByUserIdQueryValidator _validator;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IPnetSystemRepository>();
            _validator = new GetSystemsByUserIdQueryValidator(_mockRepo.Object);
        }

        [Test]
        public async Task Should_Pass_When_UserId_Is_Valid_And_Exists()
        {
            var query = new GetSystemsByUserIdQuery() { UserId = 10 };
            _mockRepo.Setup(r => r.ExistsAsync(10)).ReturnsAsync(true);

            var result = await _validator.TestValidateAsync(query);

            result.ShouldNotHaveAnyValidationErrors();
        }


        [TestCase(-1)]
        public async Task Should_Fail_When_UserId_Is_Negative(int userId)
        {
            var query = new GetSystemsByUserIdQuery { UserId = userId };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.UserId)
                 .WithErrorMessage("El UserId debe ser mayor a cero");
        }

        [TestCase(0)]
        public async Task Should_Fail_When_UserId_Is_Zero(int userId)
        {
            var query = new GetSystemsByUserIdQuery { UserId = userId };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.UserId)
                 .WithErrorMessage("El campo UserId es obligatorio");
        }

        [Test]
        public async Task Should_Fail_When_UserId_Does_Not_Exist()
        {
            var query = new GetSystemsByUserIdQuery { UserId = 999 };
            _mockRepo.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.UserId)
                .WithErrorMessage("El usuario no existe en nuestros registros.");
        }

        [Test]
        public void Should_Respect_CancellationToken()
        {
            var query = new GetSystemsByUserIdQuery { UserId = 123 };
            CancellationTokenSource cts = new CancellationTokenSource();
            cts.Cancel();

            _mockRepo.Setup(r => r.ExistsAsync(It.IsAny<int>()))
                    .Returns(Task.FromCanceled<bool>(cts.Token));


            Assert.ThrowsAsync<OperationCanceledException>(async () =>
            {
                await _validator.ValidateAsync(query, cts.Token);
            });

        }
    }

}