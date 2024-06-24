using WrightBrothersApi.Controllers;
using WrightBrothersApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WrightBrothersApi.Tests.Controllers
{
    public class PlanesControllerTests
    {
        private readonly ILogger<PlanesController> _logger;
        private readonly PlanesController _planesController;

        public PlanesControllerTests()
        {
            _logger = Substitute.For<ILogger<PlanesController>>();
            _planesController = new PlanesController(_logger);
        }

        [Fact]
        public void GetAll_ReturnsListOfPlanes()
        {
            // Act
            var result = _planesController.GetAll();

            // Assert
            var okObjectResult = (OkObjectResult)result.Result!;
            var returnedPlanes = (List<Plane>)okObjectResult.Value!;
            returnedPlanes.Should().NotBeEmpty();
            returnedPlanes.Should().HaveCount(3);
        }

        [Fact]
        public void Post_ReturnsBadRequest_WhenPlaneIsNull()
        {
            // Arrange
            Plane plane = null;

            // Act
            var result = _planesController.Post(plane);

            // Assert
            var badRequestResult = result.Result as BadRequestResult;
            badRequestResult.Should().NotBeNull();
        }

        [Fact]
        public void Post_ReturnsCreatedAtActionResult_WhenPlaneIsValid()
        {
            // Arrange
            var plane = new Plane
            {
                Id = 4,
                Name = "Test Plane",
                Year = 2022,
                Description = "This is a test plane.",
                RangeInKm = 100
            };

            // Act
            var result = _planesController.Post(plane);

            // Assert
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            createdAtActionResult.Should().NotBeNull();
            var returnedPlane = createdAtActionResult.Value as Plane;
            returnedPlane.Should().BeEquivalentTo(plane);
        }

        [Fact]
        public void GetById_ReturnsNotFound_WhenIdIsInvalid()
        {
            // Arrange
            int id = 999; // An id that does not exist in the list of planes

            // Act
            var result = _planesController.GetById(id);

            // Assert
            var notFoundResult = result.Result as NotFoundResult;
            notFoundResult.Should().NotBeNull();
        }

        [Fact]
        public void GetById_ReturnsOkResult_WhenIdIsValid()
        {
            // Arrange
            int id = 1; // An id that exists in the list of planes

            // Act
            var result = _planesController.GetById(id);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            var returnedPlane = okResult.Value as Plane;
            returnedPlane.Should().NotBeNull();
            returnedPlane.Id.Should().Be(id);
        }
    }
}