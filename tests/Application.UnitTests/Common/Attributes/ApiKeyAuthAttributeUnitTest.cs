using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Common.Attributes;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace PNetauthCoreService.Application.UnitTests.Common.Attributes
{
    [TestFixture]
    public class ApiKeyAuthAttributeUnitTest
    {
        private Mock<IPNetSystemRepository> _mockSystemRepository;
        private Mock<ILogger<ApiKeyAuthAttribute>> _mockLogger;
        private ApiKeyAuthAttribute _attribute;
        private ServiceProvider _serviceProvider;

        [SetUp]
        public void Setup()
        {
            _mockSystemRepository = new Mock<IPNetSystemRepository>();
            _mockLogger = new Mock<ILogger<ApiKeyAuthAttribute>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(_mockSystemRepository.Object);
            serviceCollection.AddSingleton(_mockLogger.Object);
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
            _mockLogger.Verify(x => x.LogWarning("API Key no proporcionada en el header X-API-KEY"), Times.Once);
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
            _mockLogger.Verify(x => x.LogWarning("SystemCode no proporcionado"), Times.Once);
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

            //_mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync((PNetSystem?)null);
            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync((PNetSystem?)null);

            // Act
            await _attribute.OnActionExecutionAsync(context, NextDelegate);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(context.Result);
            var result = context.Result as UnauthorizedObjectResult;
            Assert.AreEqual("Sistema no válido", result!.Value);
            _mockLogger.Verify(x => x.LogWarning("Sistema no encontrado: {SystemCode}", "TEST"), Times.Once);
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
                SystemXApiKey = "valid-api-key"
            };

            //_mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync(system);

            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync((PNetSystem?)null);

            // Act
            await _attribute.OnActionExecutionAsync(context, NextDelegate);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(context.Result);
            var result = context.Result as UnauthorizedObjectResult;
            Assert.AreEqual("API Key inválida", result!.Value);
            _mockLogger.Verify(x => x.LogWarning(
                "API Key inválida para sistema {SystemCode}. Esperada: {Expected}, Recibida: {Received}",
                "TEST", "valid-api-key", "invalid-api-key"), Times.Once);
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
                SystemXApiKey = "valid-api-key"
            };

            //_mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync(system);

            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync((PNetSystem?)null);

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
            _mockLogger.Verify(x => x.LogInformation("API Key validada exitosamente para sistema: {SystemCode}", "TEST"), Times.Once);
        }

        [Test]
        public async Task OnActionExecutionAsync_SystemCodeFromRequestObject_ExtractsCorrectly()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["X-API-KEY"] = "valid-api-key";
            httpContext.RequestServices = _serviceProvider;

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor());

            var requestObject = new { SystemCode = "TEST" };
            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());

            var system = new PNetSystem
            {
                SystemCode = "TEST",
                SystemXApiKey = "valid-api-key"
            };

            //_mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync(system);

            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync((PNetSystem?)null);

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
            _mockLogger.Verify(x => x.LogInformation("SystemCode obtenido: {SystemCode}", "TEST"), Times.Once);
        }

        [Test]
        public async Task OnActionExecutionAsync_SystemCodeFromRouteValues_ExtractsCorrectly()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["X-API-KEY"] = "valid-api-key";
            httpContext.RequestServices = _serviceProvider;

            var routeData = new RouteData();
            routeData.Values.Add("systemCode", "TEST");

            var actionContext = new ActionContext(
                httpContext,
                routeData,
                new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                 new Dictionary<string, object?>(),
                new object());

            var system = new PNetSystem
            {
                SystemCode = "TEST",
                SystemXApiKey = "valid-api-key"
            };

            //_mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync(system);
            _mockSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync((PNetSystem?)null);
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
            _mockLogger.Verify(x => x.LogInformation("SystemCode obtenido: {SystemCode}", "TEST"), Times.Once);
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
