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

---

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Open `PlanesControllerTests.cs` in the editor. Position your cursor after the last test method and type a comment naming the method you want — Copilot Completions will suggest the full test body:

  ```csharp
  //GetById
  ```

> [!NOTE]
> The grey ghost text that appears is Copilot Completions. Press **Tab** to accept it.

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Also open `PlanesController.cs` alongside `PlanesControllerTests.cs`. Copilot uses all open editor files as context — having the implementation file open improves the quality of the suggested test.

</details>

<details>
  <summary>Click to open Hint 3</summary>

- After accepting the first completion, press `Enter` a couple of times and type another comment to generate the next test case:

  ```csharp
  //GetById_NotFound
  ```

</details>

---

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

## Task 2: Add all missing tests using GitHub Copilot Agent Mode

Add all the missing tests with edge cases for the `PlanesController` class using GitHub Copilot Agent Mode.

> [!NOTE]
> In Lab 1.2 Task 3 you added input validation to `PlanesController.Post`. Make sure Copilot generates tests that cover those validation paths too — blank name, year out of range, and negative `RangeInKm`.

---

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Use Agent Mode to generate all missing test cases including edge cases for the `PlanesController` class.

> [!NOTE]
> By selecting specific content in your editor, GitHub Copilot will use the selected content as context. Agent Mode will write the changes directly into the file.

- Agent Mode may not generate all tests in a single pass. If it stops, prompt it to continue with any remaining methods.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Use Agent Mode to scope the work first — ask it to list what's missing before generating:

  ```
  List all the test method names that are missing for the PlanesController class.
  ```

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Then follow up in the same Agent Mode session to implement them:

  ```
  In #file:PlanesControllerTests.cs, append tests covering all missing edge cases for the PlanesController class, ensuring they follow the file's existing style.
  ```

</details>

---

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

- Copilot will generate tests that follow the NSubstitute style already used in the file. The output should look similar to:

```csharp
[Fact]
public void GetById_WithValidId_ReturnsPlane()
{
    // Arrange
    var plane = new Plane { Id = 1, Name = "Wright Flyer", Year = 1903, RangeInKm = 12 };
    _planeRepository.GetPlaneById(1).Returns(plane);

    // Act
    var result = _planesController.GetById(1);

    // Assert
    var okObjectResult = (OkObjectResult)result.Result!;
    var returnedPlane = (Plane)okObjectResult.Value!;
    returnedPlane.Id.Should().Be(1);
}

[Fact]
public void GetById_WithInvalidId_ReturnsNotFound()
{
    // Arrange
    _planeRepository.GetPlaneById(999).Returns((Plane)null);

    // Act
    var result = _planesController.GetById(999);

    // Assert
    result.Result.Should().BeOfType<NotFoundResult>();
}

[Fact]
public void Post_WithBlankName_ReturnsBadRequest()
{
    // Arrange
    var plane = new Plane { Id = 4, Name = "", Year = 1910, Description = "Test", RangeInKm = 50 };

    // Act
    var result = _planesController.Post(plane);

    // Assert
    result.Result.Should().BeOfType<BadRequestObjectResult>();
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

Create a new test class for `FlightsController` using GitHub Copilot Agent Mode, following the same coding style as `PlanesControllerTests`.

---

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Use Agent Mode with `#file` references so Copilot can see both the controller and the existing test style:

  ```
  Generate a test class for #file:FlightsController.cs using the same coding style as #file:PlanesControllerTests.cs
  ```

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Use `#file` to include specific files in your Agent Mode prompt

> [!NOTE]
> `#file` works in Agent Mode — it anchors Copilot to the exact files you want it to read and write.

</details>

---

**Expert solution**

<details>
  <summary>Click to open Expert Solution</summary>


<br/>

**Step-by-step guide:**

- Open a new Copilot Chat set to **Agent** mode and enter the following prompt:

```
Generate a test class for #file:FlightsController.cs using the same coding style as #file:PlanesControllerTests.cs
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

---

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

---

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
