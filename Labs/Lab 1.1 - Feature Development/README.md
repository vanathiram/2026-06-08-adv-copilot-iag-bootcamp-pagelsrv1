# Lab 1.1 - Retrofit and Upgrade ✈ Feature Development with GitHub Copilot

You have joined the Wright Brothers team as a new member and are excited to contribute your expertise. In your first meeting, you discover that the team uses a different technology stack than you're accustomed to, and you are surprised to be immediately assigned a task to add a new feature. All team members are busy with their own tasks and important meetings. The lead developer mentions that they recently started using GitHub Copilot, which has been a game-changer for the team, helping them understand the project and add new features. The meeting ends, leaving you to figure out how to add the new feature on your own.

With a good understanding of the project structure and how to run it locally, you are ready to begin. You check the project backlog and find the assigned user story, which involves adding a feature that allows users to update a plane in the project. However, as you explore the project, you realize there is no existing code related to updating a plane.

You start by writing a simple comment in the code editor describing the functionality you need. Instantly, GitHub Copilot generates the corresponding code for you. Encouraged by this success, you turn to GitHub Copilot Chat and describe the feature in detail. Within moments, it provides the necessary code snippets and integrates them across different parts of the project. With GitHub Copilot's assistance, you quickly implement the feature, amazed at how efficiently it has streamlined your coding process.

## Estimated time to complete

- 20 min

## Learning objectives

- By using comments in the code editor, GitHub Copilot Completions can generate code for you that corresponds to what is described in the comment.

- By describing a feature to GitHub Copilot Chat, it can generate code for you in all the necessary places.

## Use GitHub Copilot

This workshop is dedicated to learning GitHub Copilot. If you already know how to approach the problem independently, please still use GitHub Copilot completions and chat to solve the tasks, as this is essential for the hands-on labs.

## Task 0: Aerial surveillance

> [!NOTE]
> This workshop is focused on learning how to use GitHub Copilot. If you are new to coding or the technology stack, start by using GitHub Copilot for exploring the project to understand its structure and components, as outlined in this task.

In this Lab 1.1, you will add features to the backend project using GitHub Copilot Completions and GitHub Copilot Chat. You will run the project locally and interact with the API to test the new features.

Your task is to use GitHub Copilot to gather intelligence and understand the project structure and components.

<br/>

---

<br/>

**Surveillance Intelligence Gathering**

Below you can find example questions that you can ask GitHub Copilot to help you understand the backend project:

<details>
  <summary>Click to open Surveillance Intelligence 1</summary>

- Open GitHub Copilot Chat and ask about the backend project structure.

  ```sh
  @workspace What is the structure of the backend project?
  ```

</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 2</summary>

- Open GitHub Copilot Chat and ask about the programming languages and frameworks used in the project.

  ```
  @workspace What programming languages and frameworks are used in the backend project and how do they relate to the [Java|Python] framework that I am familiar with.
  ```

- Make sure to replace `[Java|Python]` with the programming language you are familiar with.

- Ask follow-up questions if you want to understands more shared concepts.

</details>


<br/>

<details>
  <summary>Click to open Surveillance Intelligence 3</summary>

- Open GitHub Copilot Chat and ask about the programming languages and frameworks used in the project.

  ```
  @workspace how to run the backend project and what is the correct directory to run the project?
  ```

</details>


<br/>


<details>
  <summary>Click to open Surveillance Intelligence 4</summary>

- Open GitHub Copilot Chat and ask about the programming languages and frameworks used in the project.

  ```
  @workspace after running the backend project, how do I access the API and how do I make changes to the API methods?
  ```

</details>

<br/>

---

<br/>

Now that you have explored the project, you are ready to start adding new features using GitHub Copilot Completions and GitHub Copilot Chat.

<br/>

## Task 1: Adding a new feature using GitHub Copilot Completions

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

<img src="../../Images/screenshot-code-completions.png" width="600">

Note: The grey code is the code completion generated by GitHub Copilot based on the `[HttpGet("search")]` attribute.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- In order to understand where to insert the new feature, discover where the feature is for managing planes in the project

  For example:

  ```sh
  @workspace Where in this project are planes managed?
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

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 1.1 - Task 1 Video](../../Videos/Lab1.1-Task1-thumbnail.png)](../../Videos/Lab1.1-Task1.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and type the following question:

  ```sh
  @workspace Where in this project are planes managed?
  ```

- GitHub Copilot will explain that the planes are managed in file `PlanesController.cs`.

- Open the `PlanesController.cs` file and write a comment to describe the feature you want to implement.

  ```csharp
  class PlanesController
  {
    [HttpPost]
    public ActionResult<Plane> Post(Plane plane)
    {
      // method body
    }

    /* **As a user**, **I want** to query planes by year, **so that** I can see a list *  all planes from a specific year.
    * 
    *  Acceptance Criteria:
    *  - The user can input a specific year to query planes.
    *  - The system returns a list of planes from the specified year.
    * - If no planes are found for the specified year, the system should inform the user appropriately.
    */
    /* GitHub Copilot Completions Code Generated */
    [HttpGet("year/{year}")]
    public ActionResult<List<Plane>> GetByYear(int year)
    {
        var planes = Planes.Where(p => p.Year == year).ToList();

        if (planes.Count == 0)
        {
            return NotFound();
        }

        return Ok(planes);
    }
    /* End of GitHub Copilot Completions Code Generated */
  }

  ```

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

- Remember to use the `@workspace` command.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 1.1 - Task 2 Video](../../Videos/Lab1.1-Task2-thumbnail.png)](../../Videos/Lab1.1-Task2.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Start by copy/pasting the user story into the GitHub Copilot Chat and ask for help on how to implement the feature.

  ```
  @workspace As a user,
    I want to be able to update a plane in the project,
    so that I can keep the information up to date.
  
  Acceptance Criteria
  - The user can update the plane's name, description, range.
  - The date and time of the last update should be recorded and displayed for the plane.
  - The system should validate the inputs to ensure data integrity before updating the plane information.
  - The user should receive a confirmation message upon successful update.
  ```

- GitHub Copilot will provide a step-by-step guide on how to implement the feature.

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
        var plane = Planes.FirstOrDefault(p => p.Id == id);
        if (plane == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(updatedPlane.Name) || string.IsNullOrWhiteSpace(updatedPlane.Description))
        {
            return BadRequest("Name and Description are required.");
        }

        plane.Name = updatedPlane.Name;
        plane.Description = updatedPlane.Description;
        plane.LastUpdated = DateTime.UtcNow;

        return Ok(new { message = "Plane updated successfully", plane });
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
