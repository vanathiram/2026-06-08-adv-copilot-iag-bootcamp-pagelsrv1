using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WrightBrothersApi.Controllers;
using WrightBrothersApi.Models;
using Xunit;
using FluentAssertions;
using Moq;

namespace WrightBrothersApi.Tests
{
    public class PlanesControllerTests
    {
        private readonly PlanesController _controller;
        private readonly Mock<ILogger<PlanesController>> _loggerMock;

        public PlanesControllerTests()
        {
            _loggerMock = new Mock<ILogger<PlanesController>>();
            _controller = new PlanesController(_loggerMock.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllPlanes()
        {
            // Act
            var result = _controller.GetAll();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            var planes = okResult.Value as List<Plane>;
            planes.Should().NotBeNull();
            planes.Should().HaveCount(3);
        }

        [Fact]
        public void GetById_ShouldReturnPlane_WhenIdIsValid()
        {
            // Act
            var result = _controller.GetById(1);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            var plane = okResult.Value as Plane;
            plane.Should().NotBeNull();
            plane.Id.Should().Be(1);
        }

        [Fact]
        public void GetById_ShouldReturnNotFound_WhenIdIsInvalid()
        {
            // Act
            var result = _controller.GetById(999);

            // Assert
            var notFoundResult = result.Result as NotFoundResult;
            notFoundResult.Should().NotBeNull();
        }

        [Fact]
        public void Post_ShouldAddPlane_WhenPlaneIsValid()
        {
            // Arrange
            var newPlane = new Plane
            {
                Id = 4,
                Name = "Wright Model B",
                Year = 1910,
                Description = "A further development of the Model A.",
                RangeInKm = 50
            };

            // Act
            var result = _controller.Post(newPlane);

            // Assert
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            createdAtActionResult.Should().NotBeNull();
            var plane = createdAtActionResult.Value as Plane;
            plane.Should().NotBeNull();
            plane.Id.Should().Be(4);

            // Verify the plane was added
            var getAllResult = _controller.GetAll().Result as OkObjectResult;
            var planes = getAllResult.Value as List<Plane>;
            planes.Should().Contain(p => p.Id == 4);
        }

        [Fact]
        public void Post_ShouldReturnBadRequest_WhenPlaneIsNull()
        {
            // Act
            var result = _controller.Post(null);

            // Assert
            var badRequestResult = result.Result as BadRequestResult;
            badRequestResult.Should().NotBeNull();
        }
    }
}