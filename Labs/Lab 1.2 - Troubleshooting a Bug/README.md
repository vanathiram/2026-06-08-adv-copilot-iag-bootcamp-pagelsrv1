# Lab 1.2 - Aviation Incident Analysis ✈ Troubleshooting a Bug with GitHub Copilot

When you are testing the new feature and exploring other features in the project, you discovered a bug. You reach out to your team members, but they are all finishing up their days and are not available to help you. You noticed that there is a bug in the same file where you added the new feature. You decided to use GitHub Copilot Chat to help you fix the bug.

## Learning objectives

- Fix issues using GitHub Copilot Chat by explaining the issue and reproduction steps

## Estimated time to complete

- 20 min

## Task 0: Aerial surveillance

In this Lab 1.2, you will use GitHub Copilot Chat to help you fix a bug in the backend project. This Lab does not require Aerial surveillance. The 
previous Lab 1.1 should have provided you with the necessary information to understand the project and fix the bug.

<br/>

## Task 1: Troubleshooting a bug

You discovered a bug in the project where it returns the wrong flight by id.
Your task is to fix the bug in the project.

Here are the reproduction steps:

1. Run the backend project locally
2. Go to the browser and navigate to `http://localhost:1903/flights/2`

  ```
  http://localhost:1903/flights/2
  ```

3. Notice that it returned the flight with the id of `3` instead of `2`

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- First, reproduce the bug by following the reproduction steps.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Run the backend locally by running the following command:

  ```sh
  cd wright-brothers-backend/WrightBrothersApi
  dotnet run
  ```

</details>

<details>
  <summary>Click to open Hint 3</summary>

- Open GitHub Copilot Chat and explain the issue and reproduction steps.

</details>

<details>
  <summary>Click to open Hint 4</summary>

- Trying making the Codespace Port 1903 Public on the `Ports` tab. <Right-click> on port 1903, change port visibility.

</details>

<br/>

---

<br/>

**Expert solutions**

<details>
  <summary>Click to open Expert Solution 1</summary>


<br/>

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 1.2 - Task 1 Video](../../Videos/Lab1.2-Task1-thumbnail.png)](../../Videos/Lab1.2-Task1.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and explain the issue and reproduction steps:

  ```
  @workspace I found a bug in the project where it returns the wrong flight by id. Here are the reproduction steps:
  1. Run the backend project locally
  2. Go to the browser and navigate to http://localhost:1903/flights/2
  3. I noticed that it returned the flight with the id of 3 instead of 2

  Can you help me fix this bug?
  ```

- GitHub Copilot will provide a solution to fix the bug.

  1.  To fix this bug, you should modify the `GetFlightById` method in the FlightRepository to search for a flight by its Id property. Here's how you can do it:

      ```csharp
      // In wright-brothers-backend/WrightBrothersApi/Repositories/FlightRepository.cs
      public Flight GetFlightById(int id)
      {
          return Flights.FirstOrDefault(f => f.Id == id);
      }
      ```

  2. After you make the changes, run the backend project locally and follow the reproduction steps to verify that the bug is fixed.

</details>

<br/>
<details>
  <summary>Click to open Expert Solution 2</summary>
  Use Copilot Agent mode with prompt

```
There's a bug in the FlightsController. When I go to /flights/2, the app returns the wrong flight — it shows the flight with ID 3 instead of 2.

Please investigate and fix the bug so that the correct flight is returned when requesting by ID. Make any updates necessary to resolve this.
```

</details>

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
