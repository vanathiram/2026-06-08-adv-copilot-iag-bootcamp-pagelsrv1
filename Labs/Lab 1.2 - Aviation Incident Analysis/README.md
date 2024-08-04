# Lab 1.2 - Aviation Incident Analysis: Troubleshooting a bug

When you are testing the new feature and exploring other features in the project, you discovered a bug. You reach out to your team members, but they are all finishing up their days and are not available to help you. You noticed that there is a bug in the same file where you added the new feature. You decided to use GitHub Copilot Chat to help you fix the bug.

## Learning objectives

- Fix issues using GitHub Copilot Chat by explaining the issue and reproduction steps

## Task 0: Aerial Surveillance

This workshop is focused on learning how to use GitHub Copilot. If you are new to coding or the technology stack, start by exploring the project to understand its structure and components, as outlined in this task. If you already know how to approach the problem by yourself, you can skip this task and move to the next one.

//TODO, refer back to the module and add the actual task with some hints and expert solution


## Task 1: Troubleshooting a bug

You discovered a bug in the project where it returns the wrong flight by id.
Your task is to fix the bug in the project.

Here are the reproduction steps:

1. Run the backend project locally
2. Go to the browser and navigate to `http://localhost:1903/flights/2`
3. Notice that it returned the flight with the id of `3` instead of `2`

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Reproduce the bug by following the reproduction steps.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Open GitHub Copilot Chat and explain the issue and reproduction steps.

</details>

<br/>

---

<br/>

**Expert solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Open GitHub Copilot Chat and explain the issue and reproduction steps:

  ```
  @workspace I found a bug in the project where it returns the wrong flight by id. Here are the reproduction steps:
  1. Run the backend project locally
  2. Go to the browser and navigate to http://localhost:1903/flights/2
  3. I noticed that it returned the flight with the id of 3 instead of 2

  Can you help me fix this bug?
  ```

- GitHub Copilot will provide a solution to fix the bug.

  1.  To fix this bug, you should modify the `GetById` method in the FlightsController to search for a flight by its Id property. Here's how you can do it:

      ```csharp
      // In wright-brothers-backend/WrightBrothersApiControllers/FlightsController.cs
      [HttpGet("{id}")]
      public ActionResult<Flight> GetById(int id)
      {
          _logger.LogInformation($"GET ✈✈✈ {id} ✈✈✈");

          var flight = Flights.FirstOrDefault(p => p.Id == id);

          if (flight == null)
          {
              return NotFound();
          }

          return Ok(flight);
      }
      ```
  //TODO: run the project and test if the bug is fixed description

</details>

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
