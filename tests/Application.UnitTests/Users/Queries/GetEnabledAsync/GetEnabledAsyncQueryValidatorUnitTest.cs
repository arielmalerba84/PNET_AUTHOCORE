using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Queries.GetEnabledAsync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Queries.GetEnabledAsync
{
    [TestFixture]
    public class GetEnabledAsyncQueryValidatorUnitTest
    {

        //private GetEnabledAsyncQueryValidator _validator;
        //private Mock<IUserRepository> _mockRepository;

        //[SetUp]
        //public void Setup()
        //{
        //    _mockRepository = new Mock<IUserRepository>();
        //    _validator = new GetEnabledAsyncQueryValidator(_mockRepository.Object);
        //}

        //[Test]
        //public void Validate_WhenIsEnabledIsTrue_ShouldBeValid()
        //{
        //    var query = new GetEnabledUser { IsEnabled = true };
        //    var result = _validator.TestValidate(query);
        //    result.ShouldNotHaveAnyValidationErrors();
        //}

        //[Test]
        //public void Validate_WhenIsEnabledIsFalse_ShouldBeValid()
        //{
        //    var query = new GetEnabledUser { IsEnabled = false };
        //    var result = _validator.TestValidate(query);
        //    result.ShouldNotHaveAnyValidationErrors();
        //}





    }
}
