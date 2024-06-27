# Challenge 1.0 - Coding 

Goal: Refresh the participants on the basics of GitHub Copilot
Scope: PlaneController.cs & New Controller.cs
Why are they doing this ...?
For every task include hints and guides to help people understand what they are doing and not get lost in a technology they don't know. e.g. Healthchecks, link them to a website explaining what a healthcheck is. `GuardRailes`

Make the Labs about Copilot and not C#

Time: 20 minutes

Some repetition from Copilot Bootcamp with some out of the box examples:

- Task: Use Copilot Chat to explore by asking questions about the project and how to run it. 

Simulate someone is new to a project is exploring the project. This training should not give any context about the project. Let them search for things in the project and let them use Copilot to understand what is going on. More-over the projects needs something special to run, maybe through docker-compose or something else?  This way we can also attach a database for the next challenges.

- Task: Complete the RestApi + Extra for the PlaneController (Copilot Completions)

- Task: Use Copilot to implement a new controller based on an existing one


### Challenge explanation (video)

### Challenge

### Hints

### Expert solution (video)

## Challenge 2: Refactoring
Scope: FlightController.cs

- Task 1: Improve the cyclometic complexity of the UpdateFlightStatus method

... Guide them what is expected ... wording is important

- Task 2. Improve code introducing a pattern to move code away from the FlightController into a Repository

- Task 3: Improve the code to save the flights to a database (using SqlRepository : IRepository with)

### Challenge explanation (video)

### Challenge

The development team is noticing that the `PlaneController` class is getting too big and hard to maintain. They want to refactor the code to make it more maintainable and testable.

- Task 1: Refactor the `PlaneController` class to use a pattern to move code away from the controller

### Hints

### Expert solution (video)

**Task 1**

- Prompt
  
```
There is too much code inside the controller methods of #file:PlanesController.cs. How do I structure it the code better?
```                        

## Challenge 3 (Optional): Configuring Nuget Include a package from NuGet and use it in the project

Add Swagger to the project and configure it to show the API documentation

Task 1: Make sure that the WebApi generates an OpenAPI document

(Add the Swagger NuGet package to the project and configure it to work)

Task 2: Integrate HealthChecks into the project and make sure that the project is Unhealthy if the SQL Server is not available

Task 2: ???