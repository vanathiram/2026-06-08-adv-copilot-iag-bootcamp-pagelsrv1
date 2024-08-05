# Lab 2.2 - Aircraft Inspections: Writing Unit Tests with GitHub Copilot

Looking at the code coverage you noticed that the project is below 20%, which can be improved. You plan a meeting with the team to look into the code coverage reporting. After the meeting you all agreed that the project should be better tested. You decide to take the initiative and start writing tests. After you have seen that GitHub Copilot can create new features and can also help you with setting up code coverage reporting, you decide to ask GitHub Copilot to help you with writing tests.

## Learning objectives

- Use GitHub Copilot to generate robuust unit tests for the project
- Use GitHub Copilot to explore edge cases in the code
- Use GitHub Copilot to generate missing tests for the project

## Task 0: Aerial Surveillance

In this Lab 2.1, you will use GitHub Copilot to help you write unit tests for the project. GitHub Copilot can help with understanding the concept of unit tests and how to write them in .NET.

Your task is to gather intelligence on unit testing concepts and how to write unit tests in .NET using GitHub Copilot.

<br/>

---

<br/>

**Surveillance Intelligence Gathering**

Below you can find example questions that you can ask GitHub Copilot to help you get insights on unit testing concepts and how to write unit tests in .NET:

<details>
  <summary>Click to open Surveillance Intelligence 1</summary>

- Open GitHub Copilot Chat and ask for insights on unit testing concepts and how to write unit tests in .NET

```
What are unit tests and how can I write them in .NET?
```

</details>


<br/>

<details>
  <summary>Click to open Surveillance Intelligence 2</summary>

- Open GitHub Copilot Chat and ask what technology is used to write unit tests in the current backend project

```
@workspace What technology is used to write unit tests in the current backend project?
```

</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 3</summary>

- Open GitHub Copilot Chat and ask how to implement a unit test in the current backend project

```
@workspace how can I add a unit test in the current backend project?
```

</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 4</summary>

- Open GitHub Copilot Chat and ask how to run the unit tests in the current backend project

```
@workspace how can I run the unit tests in the current backend project?
```

</details>

<br/>

## Task 1: Add missing test using GitHub Copilot Completions

Add the missing test cases for the `GetById` method for `PlaneController` class using GitHub Copilot Completions

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Use GitHub Copilot Completions to try and create the missing test case for the `GetById` method inside the `PlaneController` class

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure to have the `PlaneController` class open in the editor to provide context for GitHub Copilot

> [!NOTE]
> GitHub Copilot will use open files in the editor to enrich the context and provide better completions


</details>

<details>
  <summary>Click to open Hint 3</summary>

- Open the `PlaneControllerTests.cs` file inside your editor and write a `//comment` inside the class with the name of the method you want to generate, e.g. `//GetById`

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

- Open `wright-brothers-backend/WrightBrothersApi.Tests/Controllers/PlaneControllerTests.cs` class inside your editor

- Also make sure that the `wright-brothers-backend/WrightBrothersApi/Controllers/PlaneController.cs` class is open in the editor

> [!NOTE]
> GitHub Copilot will use open files in the editor to enrich the context and provide better completions

- Add the comment `//GetById` inside the class and press `Enter`

```csharp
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

Add all missing tests with edge cases for the `PlaneController` class using GitHub Copilot Chat

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot Chat all the test cases including edge cases for the `PlaneController` class.

- Use `#selection` inside Copilot Chat with all content of PlaneController selected inside the editor to make sure Copilot has all the information it needs to generate the tests and edge cases.

> [!NOTE]
> With `#selection` GitHub Copilot will use all the current selected content as context for the chat prompt

- Copilot doesn't generate all tests at once. You might want to split the task into smaller tasks.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Copilot doesn't generate all tests at once, because it is limited to the number of words it can generate at once.

- Ask GitHub Copilot to generate a list of all the `test method names` for the selected content of the `PlaneController` class.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution 1</summary>

In this solution we will use GitHub Copilot Chat to generate all the test method names for the `PlaneController` class and after use GitHub Copilot Completions to implement the tests.

- Open the `wright-brothers-backend/WrightBrothersApi/Controllers/PlaneController.cs` class inside your editor

- Press `Ctrl + A` to select all the content of the `PlaneController` class

```
List all tests including edge cases for #selection. Only give me the name of the Test Method. Example TestName: GetById_ReturnsNotFound_WhenIdIsInvalid
```

> [!NOTE]
> With `#selection` GitHub Copilot will use all the current selected content as context for the chat prompt

- Go to the `PlaneControllerTests.cs` file and paste all the generated test method names

```csharp
public class PlanesControllerTests
{
    private readonly ILogger<PlanesController> _logger;
    private readonly PlanesController _planesController
    public PlanesControllerTests()
    {
        _logger = Substitute.For<ILogger<PlanesController>>();
        _planesController = new PlanesController(_logger);
    }

    // GetAll_ReturnsAllPlanes
    // GetById_ReturnsOk_WithValidId
    // GetById_ReturnsNotFound_WhenIdIsInvalid
    // Post_ReturnsBadRequest_WhenPlaneIsNull
    // Post_AddsPlane_WhenPlaneIsValid
    // Post_ReturnsCreatedAtAction_WithValidPlane
    // GetById_ThrowsException_WhenIdIsOutOfRange

}
```

- For every commented test method, press enter and Copilot will generate the test method for you.

- Copilot will not always generate succeeding tests. If the test fails, ask Copilot to help you fix the failing tests.

</details>

<br/>

<details>
  <summary>Click to open Expert Solution 2</summary>

In this solution we will use GitHub Copilot Chat to generate all the test methods for specific methods of the `PlaneController` class e.g. `GetById`, `Post`, etc. You will also learn about `#file` to include another file in the context of the chat prompt.

- Open GitHub Copilot Chat and input the following prompt:

```
Implement all unit tests with edge cases for `GetById` method from #file:PlanesController.cs. Implement them inside #file:PlaneControllerTests.cs and apply the same coding style as the GetAll_ReturnsListOfPlanes method
```

For `#file` you are required to select the file you want to include in the context of the chat prompt.

//TODO Screenshot #file
<img src="../Images/screenshot-tbd.png" width="300">

- Copilot will generate all the tests with edge cases for the `GetById` method and it used the `PlaneControllerTests.cs` file as a base for the new tests.

```csharp
[Fact]
public void GetById_WithExistingId_ReturnsCorrectPlane()
{
    // Arrange
    var expectedId = 1;
    var expectedName = "Wright Flyer";

    // Act
    var result = _planesController.GetById(expectedId);

    // Assert
    var okObjectResult = (OkObjectResult)result.Result!;
    var returnedPlane = (Plane)okObjectResult.Value!;
    returnedPlane.Should().NotBeNull();
    returnedPlane.Id.Should().Be(expectedId);
    returnedPlane.Name.Should().Be(expectedName);
}

[Fact]
public void GetById_WithNonExistingId_ReturnsNotFound()
{
    // Arrange
    var nonExistingId = 999;

    // Act
    var result = _planesController.GetById(nonExistingId);

    // Assert
    result.Result.Should().BeOfType<NotFoundResult>();
}

[Fact]
public void GetById_WithNegativeId_ReturnsNotFound()
{
    // Arrange
    var negativeId = -1;

    // Act
    var result = _planesController.GetById(negativeId);

    // Assert
    result.Result.Should().BeOfType<NotFoundResult>();
}
```

- Copy the test methods from GitHub Copilot Chat and paste them inside the `PlaneControllerTests.cs` file.

- Run the tests and see if the tests succeed.

- If the tests fail, ask Copilot to help you fix the failing tests.

- Repeat the process for all the other methods of the `PlaneController` class.

</details>

<br/>

## Task 3: Create new test class

Create a new test class for `FlightController` class using GitHub Copilot. Make sure to use the same coding style as the `PlaneControllerTests` class.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask Copilot to create a new test class for the `FlightController` class and use the same coding style as the `PlaneControllerTests` class

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Use `#file` command to include the `PlaneControllerTests` and `FlightController` classes in the context of the chat prompt

> [!NOTE]
> With `#file` you can include other specific files in the context of the chat prompt

//TODO Screenshot #file
<img src="../Images/screenshot-tbd.png" width="300">

</details>

<br/>

---

<br/>

**Expert solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Open GitHub Copilot Chat and input the following prompt:

```
Generate a scaffold with a single implemented test for class #file:FlightController. Use the same coding style as test class #file:PlaneControllerTests
```

- Copilot will generate a scaffold test class `FlightControllerTests` for the `FlightController` class. The scaffold will contain a single implemented test method and uses the same coding style as the `PlaneControllerTests` class.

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

> [!NOTE]
> Note that the initialized `FlightController` class is different from the `PlaneController` class. It is initialized with a `IFlightRepository` mock, which is a dependency of the `FlightController` class. The test method `Get_ReturnsListOfFlights` contains a mock setup for the list of flights. GitHub Copilot understands the context that you provided with `#file` and generates the test class accordingly

- Insert the class as a file to the solution project into the `wright-brothers-backend/WrightBrothersApi.Tests/Controllers` folder.

//TODO: Screenshot to add FlightControllerTests.cs to the solution project
<img src="../Images/screenshot-tbd.png" width="300">

- Run the tests and see if the tests succeed.

- If the tests fail, ask Copilot to help you fix the failing tests.

- You can continue to add more test methods to the `FlightControllerTests` class by following the same instructions from previous task for the `PlaneController` class.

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

Follow steps from previous challenge to run code coverage report again to see if the coverage has improved.

</details>

<br/>

---

<br/>

**Expert solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Run the command from previous task to run code coverage report again to see if the coverage has improved.

- Open the code coverage report in the browser to see the updated code coverage.

- You should see a substantial increase in the code coverage percentage after adding all the new tests.

</details>

<br/>


### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
