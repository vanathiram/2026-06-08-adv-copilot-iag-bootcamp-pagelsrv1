# Lab 1.1: Adding new features to the project

You have joined the Wright Brothers team as a new team member and you are excited to start working on the project and bring your expertise to the team. In the first meeting you are suprised to learn that the team is using a different technology stack than you are used to and to a bigger surprise you are already assigned a task to add a new feature to the project. All team members are busy with their own tasks and have a very busy day full of important meetings. The lead developer tells you that they recently started using GitHub Copilot and that it has been a game-changer for them. They found that GitHub Copilot can be very helpful in understanding a project and that it can help you to add a new features to the project. The meeting is dismissed and you are left alone to figure out how to add a new feature to the project. 

You already understand the project structure and how to run the project locally, you are ready to add new features to the project. You go to the project backlog and find the user story assigned to you. The user story is about adding a new feature to the project that allows users to update a plane in the project. You start looking around in the project and notice that there is no code related to updating a plane.

//TODO Randy merge these paragraphs, they come from two different sources

## Learning objectives

- By using comments in the code editor, GitHub Copilot Completions can generate code for you that corresponds to what is described in the comment.

- By describing a feature to GitHub Copilot Chat, it can generate code for you in all the necessary places.


## Use GitHub Copilot

//TODO Randy: Add Disclaimer for only using GitHub Copilot, becauase rthe workshop is about learning GitHub Copilot. For if people already know how to approach a problem by themselves


## Task 0: Aerial Surveillance

// Disclaimer .. If you are new to coding or the technology stack, you can start by exploring the project and understanding the structure and components of the project. by following this Task. If else, you can skip this task and move to the next task.

a.k.a. gathering information.

//TODO, refer back to the module and add the actual task with some hints and expert solution


## Task 1: Adding a new feature using GitHub Copilot Completions

Add a new feature to the project that queries planes by year.

The feature is described in a user story below:

//TODO: Having a user story here is confusing.

```
As a user
I want to be able to query planes by year so that I can see all planes from a specific year.

Acceptance criteria:
- The user should be able to query planes by year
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

// TODO: Screenshots of GitHub Copilot Completions
<img src="../Images/screenshot-tbd.png" width="300">

- Generate the described feature using GitHub Copilot Completions.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Discover where the feature is for managing planes in the project

  For example:

  ```sh
  @workspace Where in this project are planes managed?
  ```

  > [!NOTE]
  > Apply what you have learned in the previous task and always start with exploring, before directly implementing the feature.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Write a comment in the code editor to describe thefeature you want to implement.

- For example:

  ```csharp
  class PlanesController
  {
    [HttpPost]
    public ActionResult<Plane> Post(Plane plane)
    {
      // Method body
    }

    // <- Write you comment here
    <---- Place your cursor here and GitHub Copilot will generate the code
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

    // Add a new feature to query planes by year
    /* GitHub Copilot Completions Code Generated */
    public ActionResult<IEnumerable<Plane>> GetByYear(int year)
    {
      var planes = Planes.Where(p => p.Year == year);
      return Ok(planes);
    }
    /* End of GitHub Copilot Completions Code Generated */
  }

  ```

</details>

<br/>
<br/>

## Task 2: Updating a plane using GitHub Copilot Chat

Add a new feature to the project that allows for updating a plane. The feature is described in a user story below:

```
As a user
I want to be able to update a plane in the project so that I can keep the information up to date.

Acceptance criteria:
- The user should be only able to update the plane's name, description, range, image
- A date and time of the last update should be added to the plane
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

- Start by copy/pasting the user story into the GitHub Copilot Chat and ask for help on how to implement the feature.

  ```sh
  @workspace how to add a feature to update planes with the following acceptance criteria:
  - The user should be only able to update the planes name, description, range, image
  - A date and time of the last update should be added to the plane
  ```

- GitHub Copilot will provide a step-by-step guide on how to implement the feature.

  1. Update the Plane Model: Add a property to track the last update time in the Plane model.

  ```csharp
  // In wright-brothers-backend/WrightBrothersApi/Models/Plane.cs
  public DateTime LastUpdated { get; set; }
  ```

  2. Add Update Endpoint: Implement an endpoint in PlanesController to handle the update request. Ensure it only allows updating the specified fields.

  ```csharp
  // In wright-brothers-backend/WrightBrothersApi/Controllers/PlanesController.cs
  [HttpPut("{id}")]
  public ActionResult<Plane> Update(int id, [FromBody] Plane update)
  {
      var plane = Planes.FirstOrDefault(p => p.Id == id);
      if (plane == null)
      {
          return NotFound();
      }

      plane.Name = updateDto.Name;
      plane.Description = updateDto.Description;
      plane.RangeInKm = updateDto.RangeInKm;
      plane.Image = updateDto.Image;
      plane.LastUpdated = DateTime.UtcNow;

      return Ok(plane);
  }
  ```

  //TODO: run the project and test the new feature step by step

  > [!IMPORTANT]
  > GitHub Copilot will vary in the generated code. Make sure to review the generated code and adjust it to fit the project.

</details>

<br/>

---

<br/>

## Optional - Bonus Tasks

//TODO: Disclaimer/Caution: There will be no guardrails and solutions provided

For if you have time left and full of curiosity, you can try these bonus tasks:

1. Add a new feature to the project that allows users to filter planes by various criteria (e.g., year, RangeInKm).

2. Add a new feature to the project that allows users to delete a plane.

3. Any other feature you can think of that would be useful for the project.


### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
