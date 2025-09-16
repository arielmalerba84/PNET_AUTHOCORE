using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Common.Attributes;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Common.Attributes
{
    [TestFixture]
    public class ApiKeyAuthAttributeUnitTest
    {
        private Mock<IPNetSystemRepository> _mockSystemRepository;
        private ApiKeyAuthAttribute _attribute;
        private ServiceProvider _serviceProvider;

        [SetUp]
        public void Setup()
        {
            _mockSystemRepository = new Mock<IPNetSystemRepository>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(_mockSystemRepository.Object);
            // Agregar un logger nulo para satisfacer la dependencia
            serviceCollection.AddSingleton<ILogger<ApiKeyAuthAttribute>>(new NullLogger<ApiKeyAuthAttribute>());
            _serviceProvider = serviceCollection.BuildServiceProvider();

            _attribute = new ApiKeyAuthAttribute();
        }

        [TearDown]
        public void TearDown()
        {
            _serviceProvider?.Dispose();
        }

        [Test]
        public async Task OnActionExecutionAsync_NoApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.RequestServices = _serviceProvider;

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());

            // Act
            await _attribute.OnActionExecutionAsync(context, NextDelegate);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(context.Result);
            var result = context.Result as UnauthorizedObjectResult;
            Assert.AreEqual("API Key no proporcionada en el header X-API-KEY", result!.Value);
        }

        [Test]
        public async Task OnActionExecutionAsync_NoSystemCode_ReturnsBadRequest()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["X-API-KEY"] = "test-api-key";
            httpContext.RequestServices = _serviceProvider;

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());

            // Act
            await _attribute.OnActionExecutionAsync(context, NextDelegate);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(context.Result);
            var result = context.Result as BadRequestObjectResult;
            Assert.AreEqual("SystemCode no proporcionado", result!.Value);
        }

        [Test]
        public async Task OnActionExecutionAsync_SystemNotFound_ReturnsUnauthorized()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["X-API-KEY"] = "test-api-key";
            httpContext.Request.QueryString = new QueryString("?systemCode=TEST");
            httpContext.RequestServices = _serviceProvider;

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());

            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync((PNetSystem?)null);

            // Act
            await _attribute.OnActionExecutionAsync(context, NextDelegate);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(context.Result);
            var result = context.Result as UnauthorizedObjectResult;
            Assert.AreEqual("Sistema no válido", result!.Value);
        }

        [Test]
        public async Task OnActionExecutionAsync_InvalidApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["X-API-KEY"] = "invalid-api-key";
            httpContext.Request.QueryString = new QueryString("?systemCode=TEST");
            httpContext.RequestServices = _serviceProvider;

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());

            var system = new PNetSystem
            {
                SystemCode = "TEST",
                RegistrationXApiKey = "valid-api-key"
            };

            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(system);

            // Act
            await _attribute.OnActionExecutionAsync(context, NextDelegate);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(context.Result);
            var result = context.Result as UnauthorizedObjectResult;
            Assert.AreEqual("API Key inválida", result!.Value);
        }

        [Test]
        public async Task OnActionExecutionAsync_ValidApiKey_CallsNextDelegate()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["X-API-KEY"] = "valid-api-key";
            httpContext.Request.QueryString = new QueryString("?systemCode=TEST");
            httpContext.RequestServices = _serviceProvider;

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());

            var system = new PNetSystem
            {
                SystemCode = "TEST",
                RegistrationXApiKey = "valid-api-key"
            };

            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(system);

            var nextCalled = false;
            ActionExecutionDelegate next = () =>
            {
                nextCalled = true;
                return Task.FromResult(new ActionExecutedContext(actionContext, new List<IFilterMetadata>(), new object()));
            };

            // Act
            await _attribute.OnActionExecutionAsync(context, next);

            // Assert
            Assert.IsTrue(nextCalled);
            Assert.IsNull(context.Result);
        }

        private Task<ActionExecutedContext> NextDelegate()
        {
            return Task.FromResult(new ActionExecutedContext(
                new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
                new List<IFilterMetadata>(),
                new object()));
        }
    }
}