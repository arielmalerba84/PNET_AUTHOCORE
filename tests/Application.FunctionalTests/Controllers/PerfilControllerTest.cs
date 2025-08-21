using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Api.Controllers;
using PNetAuthCoreService.Application.Profile.Commands.CreateProfile;
using PNetAuthCoreService.Application.Profile.Commands.DeleteProfile;
using PNetAuthCoreService.Application.Profile.Commands.UpdateProfile;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.UnitTests.Controllers
{
    public class PerfilControllerTest
    {
        private Mock<ISender> _mediatorMock = null!;
        private PerfilController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _mediatorMock = new Mock<ISender>();
            _controller = new PerfilController();
        }

        [Test]
        public async Task GetPerfilById_ReturnsPerfil_WhenExists()
        {
            var perfilId = 1;
            var perfilDto = new PerfilDto
            {
                Id = perfilId,
                Name = "PerfilAdmin",
                Description = "Perfil de administración",
<<<<<<< HEAD
                SystemId = 1,
                //IsEnabled = true,
=======
                PNetSystemId = 1,
>>>>>>> develop
                IsDeleted = false
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOnePerfilById>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PerfilDto>.Ok(perfilDto));

            var result = await _controller.GetPerfilById(_mediatorMock.Object, new GetOnePerfilById { Id = perfilId });

            Assert.IsTrue(result.Success);
            Assert.AreEqual(perfilDto.Id, result.Data.Id);
        }

        [Test]
        public async Task GetAllPerfiles_ShouldReturnPaginatedList()
        {
            var perfiles = new List<PerfilDto>
            {
<<<<<<< HEAD
                new PerfilDto { Id = 1, Name = "Admin", SystemId = 1 },
                new PerfilDto { Id = 2, Name = "Viewer", SystemId = 1 }
=======
                new PerfilDto { Id = 1, Name = "Admin", PNetSystemId = 1 },
                new PerfilDto { Id = 2, Name = "Viewer", PNetSystemId = 1 }
>>>>>>> develop
            };

            var paginated = new PaginatedList<PerfilDto>(perfiles, perfiles.Count, 1, 10);

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetActivosWithPaginationQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginated);

            var query = new GetActivosWithPaginationQuery { PageNumber = 1, PageSize = 10 };

            var result = await _controller.GetAllWithPagination(_mediatorMock.Object, query);

            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Items.Count);
        }

        [Test]
        public async Task GetPerfilesByName_ShouldReturnFilteredPaginatedList()
        {
            var perfiles = new List<PerfilDto>
            {
                new PerfilDto { Id = 1, Name = "AdminUser" },
                new PerfilDto { Id = 2, Name = "AdminViewer" }
            };

            var paginated = new PaginatedList<PerfilDto>(perfiles, perfiles.Count, 1, 10);

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetPerfilesByNameWithPaginationQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginated);

            var query = new GetPerfilesByNameWithPaginationQuery
            {
                Search = "Admin",
                PageNumber = 1,
                PageSize = 10
            };

            var result = await _controller.GetPerfilesBy(_mediatorMock.Object, query);

            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Items.Count);
        }

        [Test]
        public async Task CreatePerfil_ShouldReturnCreatedPerfil()
        {
            var command = new CreateProfileCommand
            {
                Name = "NewPerfil",
                Description = "Creación de perfil",
                DateFrom = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                SystemId = 1,
                IsDeleted = false
            };

            var createdPerfil = new PerfilDto
            {
                Id = 1,
                Name = command.Name,
                Description = command.Description,
                PNetSystemId = command.SystemId,
                CreatedAt = command.CreatedAt,
                DateFrom = command.DateFrom,
<<<<<<< HEAD
                //IsEnabled = true,
=======
>>>>>>> develop
                IsDeleted = false
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<CreateProfileCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PerfilDto>.Ok(createdPerfil));

            var result = await _controller.CretePerfil(_mediatorMock.Object, command);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(createdPerfil.Name, result.Data.Name);
        }

        [Test]
        public async Task UpdatePerfil_ShouldReturnUpdatedPerfil()
        {
            var command = new UpdateProfileCommand
            {
                ProfileId = 1,
                Description = "Actualizado",
                DateTo = DateTime.UtcNow.AddDays(5)
            };

            var updatedPerfil = new PerfilDto
            {
                Id = command.ProfileId,
                Description = command.Description,
                DateTo = command.DateTo
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<UpdateProfileCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PerfilDto>.Ok(updatedPerfil));

            var result = await _controller.UpdatePerfil(_mediatorMock.Object, command);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(command.Description, result.Data.Description);
        }

        [Test]
        public async Task DeletePerfil_ShouldSetIsDeletedTrue()
        {
            var profileId = 1;

            var deletedPerfil = new PerfilDto
            {
                Id = profileId,
                IsDeleted = true,
<<<<<<< HEAD
                //IsEnabled = false
=======
>>>>>>> develop
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<DeleteProfileCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<PerfilDto>.Ok(deletedPerfil));

            var command = new DeleteProfileCommand { Id = profileId };

            var result = await _controller.Delete(_mediatorMock.Object, command);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.Data.IsDeleted);
<<<<<<< HEAD
            //Assert.IsFalse(result.Data.IsEnabled);
=======
>>>>>>> develop
        }
    }
}
