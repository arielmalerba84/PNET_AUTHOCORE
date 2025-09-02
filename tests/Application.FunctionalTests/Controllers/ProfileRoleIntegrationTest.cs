//using Microsoft.VisualStudio.TestPlatform.TestHost;
//using NUnit.Framework;
//using PNetauthCoreService.Application.FunctionalTests;
//using System.Net;
//using System.Net.Http;
//using System.Net.Http.Json;
//using System.Threading.Tasks;

//namespace PNetauthCoreService.Application.IntegrationTests.Controllers
//{
//    [TestFixture]
//    public class ProfileRoleIntegrationTest
//    {
//        private CustomWebApplicationFactory<Program> _factory;
//        private HttpClient _client;

//        [OneTimeSetUp] // Se ejecuta una sola vez antes de todos los tests
//        public void OneTimeSetUp()
//        {
//            _factory = new CustomWebApplicationFactory<Program>();
//            _client = _factory.CreateClient();
//        }

//        [OneTimeTearDown] // Se ejecuta una sola vez al terminar todos los tests
//        public void OneTimeTearDown()
//        {
//            _client.Dispose();
//            _factory.Dispose();
//        }

//        [Test]
//        public async Task Post_Should_Assign_Roles_Successfully()
//        {
//            // Arrange
//            var command = new { ProfileId = 1, RoleId = new List<int> { 10 } };

//            // Act
//            var response = await _client.PostAsJsonAsync("/api/profile-roles", command);

//            // Assert
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
//        }

//        [Test]
//        public async Task Post_Should_Return_BadRequest_When_Role_Duplicate()
//        {
//            // Arrange
//            var command = new { ProfileId = 1, RoleId = new List<int> { 10, 10 } };

//            // Act
//            var response = await _client.PostAsJsonAsync("/api/profile-roles", command);

//            // Assert
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//        }

//        [Test]
//        public async Task Delete_Should_Remove_Role_From_Profile()
//        {
//            // Act
//            var response = await _client.DeleteAsync("/api/profile-roles/1/10");

//            // Assert
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
//        }

//        [Test]
//        public async Task Delete_Should_Return_NotFound_When_Role_Not_Assigned()
//        {
//            // Act
//            var response = await _client.DeleteAsync("/api/profile-roles/1/999");

//            // Assert
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task Post_Should_Handle_Concurrency()
//        {
//            // Arrange
//            var command = new { ProfileId = 1, RoleId = new List<int> { 20 } };

//            // Act
//            var task1 = _client.PostAsJsonAsync("/api/profile-roles", command);
//            var task2 = _client.PostAsJsonAsync("/api/profile-roles", command);

//            await Task.WhenAll(task1, task2);

//            // Assert
//            Assert.That(
//                (task1.Result.StatusCode == HttpStatusCode.Created &&
//                 task2.Result.StatusCode == HttpStatusCode.BadRequest)
//                 ||
//                (task1.Result.StatusCode == HttpStatusCode.BadRequest &&
//                 task2.Result.StatusCode == HttpStatusCode.Created),
//                Is.True,
//                "Uno de los requests debe ser Created y el otro BadRequest por concurrencia."
//            );
//        }
//    }
//}
