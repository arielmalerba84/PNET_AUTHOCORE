using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Queries.GetEnabledSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.PNetSystems.Queries
{
    public class GetEnabledSystemQueryValidatorUnitTests
    {

        private GetEnabledSystemQueryValidator _validator;
        private Mock<IPNetSystemRepository> _mockRepository;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<IPNetSystemRepository>();
            _validator = new GetEnabledSystemQueryValidator(_mockRepository.Object);
        }

        [Test]
        public void Validate_WhenIsEnabledIsTrue_ShouldBeValid()
        {
            var query = new GetEnabledSystems { IsEnabled = true };
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public void Validate_WhenIsEnabledIsFalse_ShouldBeValid()
        {
            var query = new GetEnabledSystems { IsEnabled = false };
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

       

    }
}
