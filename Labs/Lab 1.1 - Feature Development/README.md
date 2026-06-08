# Lab 1.1 - Retrofit and Upgrade ✈ Feature Development with GitHub Copilot

You've been assigned your first task on the Wright Brothers team — add new features to the API using GitHub Copilot Completions and Agent Mode.

## Estimated time to complete

- 20 min

## Learning objectives

- By using comments in the code editor, GitHub Copilot Completions can generate code for you that corresponds to what is described in the comment.

- By describing a feature to GitHub Copilot Chat, it can generate code for you in all the necessary places.

## Task 0: Bring Your Plan Forward

In Lab 1.0 you used Plan Mode to design the query-by-year feature. Before writing any code, carry that plan into this lab.

- Open your Lab 1.0 Copilot Chat session and **copy the plan** that Plan Mode generated.
- Open a new Copilot Chat and switch the mode to **Agent**.
- Paste the plan in and send it. Agent Mode will read it and confirm it understands the scope before making any changes.

> [!NOTE]
> You don't need to click **Start Implementation** in Lab 1.0 — pasting the plan text into Agent Mode here achieves the same result. You are in control of when implementation starts.

<br/>

---

<br/>

**Hints**

<details>
  <summary>Click to open Hint 1</summary>

- If you closed the Lab 1.0 chat, you can regenerate the plan quickly. Switch to **Plan Mode** and enter:

  ```
  Plan the implementation of a GET endpoint on PlanesController that accepts a year query parameter and returns all matching planes. List every file that needs to change.
  ```

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure the mode dropdown shows **Agent** before pasting the plan. Agent Mode will propose file edits — review each one before accepting.

</details>

<br/>

---

<br/>

**Expert Solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Paste the plan from Lab 1.0 into Agent Mode. Agent Mode should confirm it will change: `IPlaneRepository.cs`, `PlaneRepository.cs`, `PlanesController.cs`, and optionally `PlanesControllerTests.cs`.

- This is the Plan → Agent handoff workflow. Plan Mode designs the solution; Agent Mode executes it. Using the plan as your prompt gives Agent Mode precise scope and prevents it from making unnecessary changes.

</details>

<br/>

---

<br/>

## Task 1: Adding a new feature using GitHub Copilot Completions

> [!NOTE]
> This is the same feature you planned in Lab 1.0. Use that plan as your reference while you implement it here with Copilot Completions.

Add a new feature to the project that queries planes by year.

The feature is described in a user story below:

```markdown
**As a user**, **I want** to query planes by year, **so that** I can see a list of all planes from a specific year.

Acceptance Criteria:
- The user can input a specific year to query planes.
- The system returns a list of planes from the specified year.
- If no planes are found for the specified year, the system should inform the user appropriately.
```

> [!IMPORTANT]
> You must use GitHub Copilot Completions to ask for help on how to implement the feature.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- GitHub Copilot Completions is the feature that generates inline code completions in your editor.

> [!NOTE]
> The grey text that appears as you type is the inline completion suggested by GitHub Copilot Completions. Press **Tab** to accept it.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- In order to understand where to insert the new feature, discover where the feature is for managing planes in the project

  For example, ask in Copilot Chat (Ask Mode):

  ```
  Where in this project are planes managed?
  ```

- Remember to open the `PlanesController.cs` file to see the existing code structure and understand where to add your new method.

> [!NOTE]
> Apply what you have learned in the previous task and always start with exploring, before directly implementing the feature.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Write a comment in the code editor to describe the feature you want to implement.

- For example:

  ```csharp
  public class PlanesController
  {
    [HttpPost]
    public ActionResult<Plane> Post(Plane plane)
    {
      // Method body
    }

    /* **As a user**, **I want** to query planes by year, **so that** I can see a list *  all planes from a specific year.
    * 
    *  Acceptance Criteria:
    *  - The user can input a specific year to query planes.
    *  - The system returns a list of planes from the specified year.
    * - If no planes are found for the specified year, the system should inform the user appropriately.
    */
    <---- Place your cursor here and wait for GitHub Copilot Completions to generate the code
  }
  ```

  </details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

- Ask in Copilot Chat (Ask Mode):

  ```
  Where in this project are planes managed?
  ```

- GitHub Copilot will explain that the planes are managed in `PlanesController.cs`.

- Open `PlanesController.cs` and write a comment describing the feature you want to implement, then wait for Copilot Completions to suggest the code:

  ```csharp
  /* **As a user**, **I want** to query planes by year, **so that** I can see a list of
   * all planes from a specific year.
   *
   * Acceptance Criteria:
   * - The user can input a specific year to query planes.
   * - The system returns a list of planes from the specified year.
   * - If no planes are found for the specified year, return NotFound.
   */
  // GitHub Copilot Completions will generate:
  [HttpGet("year/{year}")]
  public ActionResult<List<Plane>> GetByYear(int year)
  {
      var planes = _planeRepository.GetAllPlanes()
          .Where(p => p.Year == year)
          .ToList();

      if (planes.Count == 0)
      {
          return NotFound();
      }

      return Ok(planes);
  }
  ```

- Press **Tab** to accept the completion, then test with `GET /planes/year/1903`.

</details>

<br/>
<br/>

## Task 2: Updating a plane using GitHub Copilot Chat

Add a new feature to the project that allows for updating a plane.

The feature is described in a user story below:

```markdown
**As a user**,
**I want** to be able to update a plane in the project,
**so that** I can keep the information up to date.

Acceptance Criteria

- The user can update the plane's name, description, range.
- The date and time of the last update should be recorded and displayed for the plane.
- The system should validate the inputs to ensure data integrity before updating the plane information.
- The user should receive a confirmation message upon successful update.
```

> [!IMPORTANT]
> You must use GitHub Copilot Chat to ask for help on how to implement the feature.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Copy/paste the user story into the GitHub Copilot Chat and ask for help on how to implement the feature.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Paste the user story directly into Copilot Chat with the mode set to **Agent**. Agent Mode will find the right files and implement the changes across the project.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

- Switch Copilot Chat to **Agent** mode and paste the user story directly:

  ```
  As a user,
    I want to be able to update a plane in the project,
    so that I can keep the information up to date.

  Acceptance Criteria
  - The user can update the plane's name, description, range.
  - The date and time of the last update should be recorded and displayed for the plane.
  - The system should validate the inputs to ensure data integrity before updating the plane information.
  - The user should receive a confirmation message upon successful update.
  ```

- Agent Mode will search the project, identify the relevant files, and implement the feature. Review each proposed change before accepting. GitHub Copilot will provide the following implementation:

  1. Update the `Plane` Model: Add a property to record the last update timestamp.

    ```csharp
    namespace WrightBrothersApi.Models
    {
        public class Plane
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Year { get; set; }
            public string Description { get; set; }
            public int RangeInKm { get; set; }
            public DateTime LastUpdated { get; set; } // New property
        }
    }
    ```

  2. Add Update Method in `PlanesController`: Implement an endpoint to update the plane's information.

    ```csharp
    [HttpPut("{id}")]
    public ActionResult Update(int id, Plane updatedPlane)
    {
        var plane = _planeRepository.GetPlaneById(id);
        if (plane == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(updatedPlane.Name) || string.IsNullOrWhiteSpace(updatedPlane.Description))
        {
            return BadRequest("Name and Description are required.");
        }

        updatedPlane.Id = id;
        var updated = _planeRepository.UpdatePlane(updatedPlane);

        return Ok(new { message = "Plane updated successfully", plane = updated });
    }
    ```

  3. GitHub Copilot will also suggest changes to unit test the feature in the `PlanesControllerTests.cs` file. And it also suggested changes to the frontend project to display the last update timestamp for the plane.

  4. NOTE: GitHub Copilot will vary in the generated code. Make sure to review the generated code and adjust it to fit the project.

</details>

<br/>

---

<br/>

## Optional - Bonus Tasks

> [!CAUTION]
> Please be aware that this challenge does not include guardrails or provided solutions. You are encouraged to navigate and solve the tasks independently, which will help enhance your problem-solving skills and deepen your understanding of the frameworks and technologies involved.

For if you have time left and full of curiosity, you can try these bonus tasks:

1. Add a new feature to the project that allows users to filter planes by various criteria (e.g., year, RangeInKm).

2. Add a new feature to the project that allows users to delete a plane.

3. Any other feature you can think of that would be useful for the project.


### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;

---

➡️ Continue to [Lab 1.2 • Troubleshooting a Bug](../Lab%201.2%20-%20Troubleshooting%20a%20Bug/README.md)
