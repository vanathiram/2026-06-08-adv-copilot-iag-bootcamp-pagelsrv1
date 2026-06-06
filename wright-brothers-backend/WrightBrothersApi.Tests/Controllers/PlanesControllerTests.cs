using WrightBrothersApi.Controllers;
using WrightBrothersApi.Models;
using WrightBrothersApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WrightBrothersApi.Tests.Controllers
{
    public class PlanesControllerTests
    {
        private readonly ILogger<PlanesController> _logger;
        private readonly IPlaneRepository _planeRepository;
        private readonly PlanesController _planesController;

        public PlanesControllerTests()
        {
            _logger = Substitute.For<ILogger<PlanesController>>();
            _planeRepository = Substitute.For<IPlaneRepository>();
            _planeRepository.GetAllPlanes().Returns(new List<Plane>
            {
                new Plane { Id = 1, Name = "Wright Flyer", Year = 1903, Description = "First powered aircraft.", RangeInKm = 12 },
                new Plane { Id = 2, Name = "Wright Flyer II", Year = 1904, Description = "Refined Flyer.", RangeInKm = 24 },
                new Plane { Id = 3, Name = "Wright Model A", Year = 1908, Description = "First commercial airplane.", RangeInKm = 40 }
            });
            _planesController = new PlanesController(_logger, _planeRepository);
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
    }
}