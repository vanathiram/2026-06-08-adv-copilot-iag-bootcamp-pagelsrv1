using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WrightBrothersApi.Tests.Controllers
{
    public class FlightsControllerTests
    {
        private readonly ILogger<FlightsController> _logger;
        private readonly IFlightRepository _flightRepository;
        private readonly FlightsController _flightsController;

        public FlightsControllerTests()
        {
            _logger = Substitute.For<ILogger<FlightsController>>();
            _flightRepository = Substitute.For<IFlightRepository>();
            _flightsController = new FlightsController(_logger, _flightRepository);
        }

        [Fact]
        public void Get_ReturnsListOfFlights()
        {
            // Arrange
            var mockFlights = new List<Flight>
            {
                new Flight { /* Initialize properties as needed */ },
                new Flight { /* Initialize properties as needed */ },
                new Flight { /* Initialize properties as needed */ }
            };
            _flightRepository.GetAllFlights().Returns(mockFlights);

            // Act
            var result = _flightsController.Get();

            // Assert
            var okObjectResult = (OkObjectResult)result.Result!;
            var returnedFlights = (List<Flight>)okObjectResult.Value!;
            returnedFlights.Should().NotBeEmpty();
            returnedFlights.Should().HaveCount(3);
        }
    }
}