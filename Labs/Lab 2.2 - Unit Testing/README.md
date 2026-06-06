# Lab 2.2 - Aircraft Inspections ✈ Unit Testing with GitHub Copilot

Looking at the code coverage you noticed that the project is below 20%, which can be improved. You plan a meeting with the team to look into the code coverage reporting. After the meeting you all agreed that the project should be better tested. You decide to take the initiative and start writing tests. After you have seen that GitHub Copilot can create new features and can also help you with setting up code coverage reporting, you decide to ask GitHub Copilot to help you with writing tests.

## Estimated time to complete

- 20 min

## Learning objectives

- Use GitHub Copilot to generate robust unit tests for the project
- Use GitHub Copilot to explore edge cases in the code
- Use GitHub Copilot to generate missing tests for the project

## Task 1: Add missing test using GitHub Copilot Completions

Add the missing test cases for the `GetById` method for `PlanesController` class using GitHub Copilot Completions.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Use Copilot Chat with this prompt:

  ```
  In #file:PlanesControllerTests.cs, append tests covering all missing edge cases for the GetById() method, ensuring they follow the file's existing style.
  ```

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure to have the `PlanesController` class open in the editor to provide context for GitHub Copilot.

> [!NOTE]
> GitHub Copilot will use open files in the editor to enrich the context and provide better completions

</details>

<details>
  <summary>Click to open Hint 3</summary>

- Open the `PlanesControllerTests.cs` file inside your editor and write a `//comment` inside the class with the name of the method you want to generate, e.g. `//GetById`

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

- Open `wright-brothers-backend/WrightBrothersApi.Tests/Controllers/PlanesControllerTests.cs`

- Also open `wright-brothers-backend/WrightBrothersApi/Controllers/PlanesController.cs` in the editor

> [!NOTE]
> GitHub Copilot will use open files in the editor to enrich the context and provide better completions

- Add the comment `//GetById` inside the class and press `Enter`

```csharp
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
            new Plane { Id = 1, Name = "Wright Flyer", Year = 1903, RangeInKm = 12 },
            new Plane { Id = 2, Name = "Wright Flyer II", Year = 1904, RangeInKm = 24 },
            new Plane { Id = 3, Name = "Wright Model A", Year = 1908, RangeInKm = 40 }
        });
        _planesController = new PlanesController(_logger, _planeRepository);
    }

    [Fact]
    public void GetAll_ReturnsListOfPlanes()
    {
        // method body
    }

    //GetById
    //<-- Place your cursor here
}
```

- GitHub Copilot will generate the test case for the `GetById_WithValidId_ReturnsPlane` method

```csharp
public class PlanesControllerTests
{
    public PlanesControllerTests()
    {
      // constructor body
    }

    [Fact]
    public void GetAll_ReturnsListOfPlanes()
    {
        // method body
    }

    [Fact]
    public void GetById_WithValidId_ReturnsPlane()
    {
        var id = 1;

        var result = _planesController.GetById(id);

        var okObjectResult = (OkObjectResult)result.Result!;
        var returnedPlane = (Plane)okObjectResult.Value!;
        returnedPlane.Id.Should().Be(id);
    }
}
```

- GitHub Copilot will generate the test case that is missing for the `GetById` method and also apply the same coding style as the existing tests

- Accept the completion by pressing `Tab`

- Press `Enter` a few until GitHub Copilot generates another test case for the `GetById` method

- Make sure to run the tests and see if the tests succeed

</details>

<br/>

## Task 2: Add all missing tests using GitHub Copilot Chat

Add all the missing tests with edge cases for the `PlanesController` class using GitHub Copilot Chat

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot Chat all the test cases including edge cases for the `PlanesController` class.

> [!NOTE]
> By selecting specific content in your editor, GitHub Copilot will use the selected content as context for generating suggestions and completions.

- Copilot doesn't generate all tests at once. You might want to split the task into smaller tasks.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Use Copilot Chat to generate a list of test method names first:

  ```
  Generate a list of all the test method names for the PlanesController class.
  ```

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Use Copilot Chat with this prompt to generate all the missing tests:

  ```
  In #file:PlanesControllerTests.cs, append tests covering all missing edge cases for the PlanesController class, ensuring they follow the file's existing style.
  ```

</details>

---

<br/>

**Expert solutions**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution 1</summary>

<br/>

In this solution we will use Copilot Agent Mode to generate all missing tests for the `PlanesController` class.

- Open the `wright-brothers-backend/WrightBrothersApi/Controllers/PlanesController.cs` class inside your editor

- Press `Ctrl + A` to select all the content of the `PlanesController` class

```
In #file:PlanesControllerTests.cs, append tests covering all missing edge cases for the PlanesController class, ensuring they follow the file's existing style. Use NSubstitute for mocking IPlaneRepository.
```

> [!NOTE]
> By selecting specific content in your editor, GitHub Copilot will use the selected content as context for generating suggestions and completions.

- Go to the `PlanesControllerTests.cs` file and paste all the generated test method names

```csharp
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
```

- Run the tests and see if the tests succeed.

</details>

<br/>

<details>
  <summary>Click to open Expert Solution 2</summary>
- Try using Copilot Agent mode to generate all the test method names for the `PlanesController` class.

```
Append tests to the PlanesControllerTests file covering all missing edge cases for the PlanesController class, ensuring they follow the file’s existing style. Once updated, run all the tests and recreate the html report
```

</details>

<br/>

## Task 3: Create new test class based on existing test class

Create a new test class for `FlightController` class using GitHub Copilot Chat. Make sure to use the same coding style as the `PlanesControllerTests` class.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask Copilot to create a new test class for the `FlightController` class and use the same coding style as the `PlanesControllerTests` class:

  ```
  Generate a test class for #file:FlightsController.cs using the same coding style as #file:PlanesControllerTests.cs
  ```

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Use `#file` command to include the `PlanesControllerTests` and `FlightController` classes in the context of the chat prompt

> [!NOTE]
> With `#file` you can include other specific files in the context of the chat prompt

</details>

<br/>

---

<br/>

**Expert solution**

<details>
  <summary>Click to open Expert Solution</summary>


<br/>

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 2.2 - Task 3 Video](../../Videos/Lab2.2-Task3-thumbnail.png)](../../Videos/Lab2.2-Task3.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and input the following prompt:

```
Generate a test class for #file:FlightController. Use the same coding style as test class #file:PlanesControllerTests
```

- Copilot will generate a scaffold test class `FlightControllerTests` for the `FlightController` class. The scaffold will contain a single implemented test method and uses the same coding style as the `PlanesControllerTests` class.


```csharp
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
```

Note: that the initialized `FlightController` class is different from the `PlanesController` class. It is initialized with a `IFlightRepository` mock, which is a dependency of the `FlightController` class. The test method `Get_ReturnsListOfFlights` contains a mock setup for the list of flights. GitHub Copilot understands the context that you provided with `#file` and generates the test class accordingly

- Insert the class as a file to the solution project into the `wright-brothers-backend/WrightBrothersApi.Tests/Controllers` folder.

- Run the tests and see if the tests succeed.

- If the tests fail, ask Copilot to help you fix the failing tests.

- You can continue to add more test methods to the `FlightControllerTests` class by following the same instructions from previous task for the `PlanesController` class.

</details>

<br/>

## Task 4: Run code coverage report again

Run code coverage report again to see if the coverage has improved

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Make sure `dotnet-reportgenerator-globaltool` is installed. If not, install it first:

  ```sh
  dotnet tool install -g dotnet-reportgenerator-globaltool
  ```

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Run the test command with coverage collection from the repo root:

  ```
  dotnet test wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
  ```

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- After generating the report, compare the coverage percentage to the initial run. Adding tests in Tasks 1 and 2 should produce a substantial improvement.

</details>

<br/>

---

<br/>

**Expert solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Run the tests with coverage collection:

  ```sh
  dotnet test wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
  ```

- Regenerate the HTML report:

  ```sh
  reportgenerator -reports:wright-brothers-backend/WrightBrothersApi.Tests/coverage.cobertura.xml -targetdir:coveragereport -reporttypes:Html
  ```

- Open `coveragereport/index.html` in the browser. Coverage should now be well above the 20% threshold — adding tests in Tasks 1–3 typically lifts it from under 20% to 60%+.

</details>

<br/>


### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;

---

➡️ Continue to [Lab 3.1 • Frontend Styling](../Lab%203.1%20-%20Frontend%20Styling/README.md)
