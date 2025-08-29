using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Security.Queries.GeneratePassword;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Security.Queries
{
    
    
        [TestFixture]
        public class GeneratePasswordQueryTests
        {
            private Mock<ISecmanApiClient> _secmanApiClientMock;
            private GeneratePasswordQueryHandler _handler;

            [SetUp]
            public void Setup()
            {
                _secmanApiClientMock = new Mock<ISecmanApiClient>();
                _handler = new GeneratePasswordQueryHandler(_secmanApiClientMock.Object);
            }

            [Test]
            public async Task Handle_Should_Return_Success_When_Api_Returns_ValidPassword()
            {
                // Arrange
                var expectedDto = new GeneratePasswordDto
                {
                    // acá podés agregar propiedades según lo que tenga tu DTO
                    // Ejemplo: Password = "StrongPass!23"
                };

                var expectedResponse = ResultResponse<GeneratePasswordDto>.Ok(expectedDto);

                _secmanApiClientMock
                    .Setup(c => c.GeneratePasswordAsync())
                    .ReturnsAsync(expectedResponse);

                var query = new GeneratePasswordQuery();

                // Act
                var result = await _handler.Handle(query, CancellationToken.None);

                // Assert
                Assert.IsTrue(result.Success);
                Assert.IsNotNull(result.Data);
                Assert.AreEqual(expectedDto, result.Data);

                _secmanApiClientMock.Verify(c => c.GeneratePasswordAsync(), Times.Once);
            }

            [Test]
            public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
            {
                // Arrange
                var expectedResponse = ResultResponse<GeneratePasswordDto>.Failure();

                _secmanApiClientMock
                    .Setup(c => c.GeneratePasswordAsync())
                    .ReturnsAsync(expectedResponse);

                var query = new GeneratePasswordQuery();

                // Act
                var result = await _handler.Handle(query, CancellationToken.None);

                // Assert
                Assert.IsFalse(result.Success);
                Assert.IsNull(result.Data);

                _secmanApiClientMock.Verify(c => c.GeneratePasswordAsync(), Times.Once);
            }
        }
    }



