# 2.0 Testing 

## Challenge 1: Reporting on Test Coverage

To enhance the quality and reliability of our software products by integrating code coverage reporting into our development and testing processes.

### Challenge explanation (video)

### Challenge

The development team is lacking insights into the code coverage of the project. They want to see the coverage in a more visual way, to understand which parts of the code are not being tested.

Currently the project does not gather coverage information.

- Task 1: Gather coverage reporting for the WebApi project
- Task 2: Display the code coverage in the browser
- Task 3: ...

### Expert solution (video)

- @workspace how do i get insights on code coverage for my web api project?

- how do i display the code coverage in the browser?

---- OR ----

- Single prompt solution

```sh
@workspace Gather coverage reporting for a c# project and display it in HTML format and open it in the browser through a command.
```

### Hints 

1. Ask copilot chat how to get insights in code coverage in the web api project
1. Ask copilot to display the code coverage in the browser

### Written out solution

TODO: Write out the solution


## Challenge 2: Unit Testing to enhance the code coverage

Looking at the code coverage the team noticed that the project is below the expected coverage. They want to increase the coverage to 80% line coverage.

### Challenge explanation (video)

### Challenge

- Task 1: Cover the missing tests for the `PlaneController` class
- Task 2: Create new test class for `FlightController` class

### Hints

- GitHub Copilot can not generate all unit tests at once. You may need to do it in intermediately steps.
- GitHub Copilot might not generate the correct boilerplate code for your class. You must include the class into Copilot context by using `#file`

### Expert solution (video)

**Task 1**

- Generate test cases for the `Post` method in the `PlaneController` class

```sh
Implement all unit tests with edge cases for the Post method from #file:PlanesController.cs. Implement them inside #file:PlaneControllerTests.cs and apply the same coding style as the GetAll_ReturnsListOfPlanes method
```

- Generate test cases for the `GetById` method in the `PlaneController` class

```sh
Implement all unit tests with edge cases for the GetById method from #file:PlanesController.cs. Implement them inside #file:PlaneControllerTests.cs and apply the same coding style as the GetAll_ReturnsListOfPlanes method
```

- Re-run code coverage and check if `PlaneController` is now at 100% line coverage

**Task 2**

- Generate a scaffold test class for the `FlightController` class

```sh
Generate a scaffold with a single implemented test for class #file:FlightController.cs. Use the same coding style as test class #file:PlaneControllerTests.cs
```

- Insert class as file to the solution project

- Generate all test method names with edge cases for the `FlightController` class

```
List all tests including edge cases for #selection. Only give me the name of the Test Method. Example TestName: GetById_ReturnsNotFound_WhenIdIsInvalid
```

`#selection` is all content of class FlightController

- Copy/Paste the list of the test methods into the test class

```csharp
public class FlightsControllerTests
    {
        private readonly ILogger<FlightsController> _logger;
        private readonly FlightsController _flightsController;

        public FlightsControllerTests()
        {
            _logger = Substitute.For<ILogger<FlightsController>>();
            _flightsController = new FlightsController(_logger);
        }

        // Post_ReturnsCreatedAtAction_WhenFlightIsValid
        // Post_ReturnsBadRequest_WhenFlightIsNull
        // GetById_ReturnsOk_WhenIdIsValid
        // GetById_ReturnsNotFound_WhenIdIsInvalid
        // UpdateFlightStatus_ReturnsOk_WhenStatusIsValid
        // UpdateFlightStatus_ReturnsBadRequest_WhenStatusIsInvalid
        // UpdateFlightStatus_ReturnsNotFound_WhenIdIsInvalid
        // TakeFlight_ReturnsOk_WhenFlightLengthIsValid
        // TakeFlight_ThrowsException_WhenFuelRangeIsZero
        // TakeFlight_ReturnsNotFound_WhenIdIsInvalid
        // LightningStrike_ReturnsOk_WhenIdIsValid
        // LightningStrike_ReturnsNotFound_WhenIdIsInvalid
        // CalculateAerodynamics_ReturnsOk_WhenIdIsValid
        // CalculateAerodynamics_ReturnsNotFound_WhenIdIsInvalid
        // CalculatePrimes_ReturnsCorrectPrimes_WhenRangeIsValid
        // CalculatePrimes_ReturnsEmptyList_WhenRangeIsInvalid
        // IsPrime_ReturnsTrue_WhenNumberIsPrime
        // IsPrime_ReturnsFalse_WhenNumberIsNotPrime
        // IsPrime_ReturnsFalse_WhenNumberIsLessThanTwo
        // UpdateFlightStatus_ReturnsBadRequest_WhenTryingToBoardPastDepartureTime
        // UpdateFlightStatus_ReturnsBadRequest_WhenTryingToDepartBeforeBoarding
        // UpdateFlightStatus_ReturnsBadRequest_WhenTryingToBeInAirBeforeDeparting
        // UpdateFlightStatus_ReturnsBadRequest_WhenTryingToLandBeforeBeingInAir
        // UpdateFlightStatus_ReturnsBadRequest_WhenTryingToCancelPastDepartureTime
        // UpdateFlightStatus_ReturnsBadRequest_WhenTryingToDelayCancelledFlight
        // TakeFlight_ReducesFuelRange_WhenFuelTankLeakIsTrue
        // TakeFlight_DoesNotReduceFuelRange_WhenFuelTankLeakIsFalse
        // LightningStrike_CausesRecursion_WhenCalled
        // CalculateAerodynamics_ReturnsInExpectedTime_WhenCalled
        // CalculatePrimes_ReturnsCorrectCount_WhenRangeIsValid
        // IsPrime_ReturnsFalse_WhenNumberIsDivisibleByAnotherNumber
        // IsPrime_ReturnsTrue_WhenNumberIsOnlyDivisibleByOneAndItself
```

- Make sure to open `FlightController.cs` file

- Let GitHub Copilot Completions now generate the test methods for you

- Run the tests regularly and use GitHub Copilot to fix tests that are failing

## Challenge 3 (Optional): Integration Testing

`TestContainers`?

### Challenge

The team wants to add integration tests to the project to ensure that the API is working as expected.

- Task 1: Create a new integration test project that starts the WebApi project in memory
- Task 2: Include Integration test project to code coverage
- Task 3: Create a test that checks if the `Get` method of the `PlaneController` returns a list of planes

### Hints

- Ask Copilot to create a new project for integration testing

- The WebApi uses the minimal API approach. Make sure to use `Program` instead of `Startup` class in the `WebApplicationFactory`.

- Make sure that code coverage report generator picks up the integration tests files

### Expert solution (video)

**Task 1**

- Create a new integration test project

```sh
@workspace create a new integration test project that starts the WebApi project in memory.
```

- Follow the detailed instructions provided by GitHub Copilot

- Run unit tests and check if the integration test project is included in the code coverage


**Task 2**