# Lab 4.1 - Auto-Pilot Mode ✈ Pipeline Automation with GitHub Copilot

After finishing up the frontend changes locally on your machine, you are wondering how these changes will be deployed to the production website. When you ask your team members about this, they will tell you that they just build the frontend locally, created a zip file and uploaded it to the server, exactly like the deployment manual describes. You are not satisfied with this manual process, because it's prone to errors and takes at least 1 hour to complete everytime the team wants to deploy a new version of the application. You are confident that GitHub Copilot can create code for pipelines and automation.

## Estimated time to complete

- 20 min

## Learning objectives

- Use GitHub Copilot to explain the goal of automatically building the frontend and backend projects.
- Use GitHub Copilot to explain rules for GitHub Actions.
- Use GitHub Copilot to create a GitHub Actions workflow for automating the build process.
- Understand how to integrate automated tests into the GitHub Actions workflow to ensure code quality before deployment.
- Learn how to set up continuous deployment to automatically deploy successful builds to the production server.


## Task 0: Aerial surveillance

In this Lab 4.1, you will use GitHub Copilot to automate the build and deployment process of the frontend and backend projects.

Your task is to gather intelligence using GitHub Copilot about why it is important to automate the build and deployment process. You will also learn about GitHub Actions and how to use it to automate the build process.

**Surveillance Intelligence Gathering**

Below you can find example questions that you can ask GitHub Copilot to help you get insights on pipelines and automation.

<details>
  <summary>Click to open Surveillance Intelligence 1</summary>

- Open GitHub Copilot Chat and ask for insights on why it is important to automate the build and deployment process.

```
Why is it important to automate the build and deployment process?
```

</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 2</summary>

- Open GitHub Copilot Chat and ask for insights on GitHub Actions and how it can be used to automate the build process.

```
What are GitHub Actions and how can it be used to automate the build process?
```

</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 3</summary>

- Open GitHub Copilot Chat and ask how to run GitHub Action workflows and where to find the results.

```
How do I run GitHub Action workflows and where can I find the results?
```

</details>

<br/>

## Task 1: Automate the build process for the backend application

Create a build and testing pipeline for the backend application. The pipeline should automate the following:
- Install dependencies
- Run the tests
- Build the backend project

Consider using GitHub Actions for the workflow to ensure code quality before deployment.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to use `GitHub Actions` or a pipeline tool of your choice to create a build pipeline for the backend project.

- Note: Preferably, use GitHub Actions as it is integrated with GitHub and you can see the build pipeline. Feel free to experiment with other pipeline tools as well.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Tell GitHub Copilot explicitly that the backend project is a .NET 10.0 project. This will help GitHub Copilot to suggest the correct commands to build and test the project.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Make sure to run the pipeline locally using `act` to ensure that it works as expected.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

> [!IMPORTANT]
> GitHub Copilot will likely suggest old versions of Actions. Make sure to update the versions to the latest ones. You can find the latest versions on the [GitHub Actions Marketplace](https://github.com/marketplace?type=actions)

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 4.1 - Task 1 Video](../../Videos/Lab4.1-Task1-thumbnail.png)](../../Videos/Lab4.1-Task1.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  @workspace Create a build pipeline for the backend application. The build pipeline should do the following:
  - Install dependencies
  - Run the tests
  - Build the backend project

  The backend project is a .NET 10.0 project.
  ```

- GitHub Copilot will suggest the following YAML file:

  ```yaml
  name: CI Pipeline

  on:
    push:
      branches:
        - main
    pull_request:
      branches:
        - main

  jobs:
    build-and-test:
      runs-on: ubuntu-latest

      steps:
      - name: Checkout code
        uses: actions/checkout@v3

      - name: Set up .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.0.x'

      - name: Restore dependencies
        run: dotnet restore wright-brothers-backend/WrightBrothersApi.sln

      - name: Build the project
        run: dotnet build --no-restore wright-brothers-backend/WrightBrothersApi.sln

      - name: Run tests
        run: dotnet test --no-build wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj
  ```

 - Note: GitHub Copilot managed to create this pipeline by reading the README.md file of the backend project, to analyse it's a .NET 10.0 project and the information about building and testing the project.

- Create a new file `.github/workflows/backend-build.yml` with the suggested YAML file in the root of your repository.

- Now you will run the pipeline locally using `act`. Act is a tool that allows you to run GitHub Actions locally. It's already installed for your current environment. If you are using your local machine, you can install it by following the instructions on the [https://nektosact.com/installation/index.html](https://nektosact.com/installation/index.html).

- Let's now run the backend pipeline locally using the following command:

  ```bash
  act -W .github/workflows/backend-build.yml --quiet
  ```

- ✔️ All the steps in the pipeline should run successfully.

- An alternative way to run the pipeline is to push the changes to the remote repository and see the pipeline in action.

</details>

<br/>

---

<br/>


## Task 2: Automate the build process for the frontend application

In this task, you will create another build pipeline for the frontend application. This pipeline contain some additional steps compared to the backend pipeline.

Create a build pipeline for the frontend application using GitHub Copilot. The build pipeline should do the following:
- Install dependencies
- Install Playwright
- Install Playwright dependencies
- Run the playwright tests
- Build the frontend project for production

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to use `GitHub Actions` to create a build pipeline for the frontend project.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- GitHub Copilot will suggest to create a `.github/workflows` directory with a YAML file in it.

- Make sure to commit the `.github/workflows` directory to the `main` branch in order to run the pipeline.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>


- Make sure to run the pipeline locally using `act` to ensure that it works as expected.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

> [!IMPORTANT]
> GitHub Copilot will likely suggest old versions of Actions. Make sure to update the versions to the latest ones. You can find the latest versions on the [GitHub Actions Marketplace](https://github.com/marketplace?type=actions)

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 4.1 - Task 2 Video](../../Videos/Lab4.1-Task2-thumbnail.png)](../../Videos/Lab4.1-Task2.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  @workspace Create a build pipeline for the frontend application. The build pipeline should do the following:
  - Install dependencies
  - Playwright Install
  - Install Playwright dependencies
  - Run the playwright tests
  - Build the frontend project for production
  ```

- GitHub Copilot will suggest the following YAML file:

  ```yaml
  name: Frontend Build Pipeline

  on:
    push:
      branches:
        - main
    pull_request:
      branches:
        - main

  jobs:
    build:
      runs-on: ubuntu-latest

      steps:
        - name: Checkout code
          uses: actions/checkout@v3

        - name: Set up Node.js
          uses: actions/setup-node@v3
          with:
            node-version: '18'

        - name: Install dependencies
          run: npm install
          working-directory: wright-brothers-frontend

        - name: Playwright Install
          run: npx playwright install
          working-directory: wright-brothers-frontend

        - name: Install Playwright dependencies
          run: npx playwright install-deps
          working-directory: wright-brothers-frontend

        - name: Run Playwright tests
          run: npm run test-ct
          working-directory: wright-brothers-frontend

        - name: Build frontend project for production
          run: npm run build:prod
          working-directory: wright-brothers-frontend
  ```

- Create a new file `.github/workflows/frontend-build.yml` with the suggested YAML file in the root of your repository.

- Now you will run the pipeline locally using `act`. Act is a tool that allows you to run GitHub Actions locally. It's already installed for your current environment. If you are using your local machine, you can install it by following the instructions on the [https://nektosact.com/installation/index.html](https://nektosact.com/installation/index.html).

- Let's now run the frontend pipeline locally using the following command:

  ```bash
  act -W .github/workflows/frontend-build.yml --quiet
  ```

- ✔️ All the steps in the pipeline should run successfully.

</details>

<br/>

---

<br/>


## Optional - Bonus Tasks

> [!CAUTION]
> Please be aware that this challenge does not include guardrails or provided solutions. You are encouraged to navigate and solve the tasks independently, which will help enhance your problem-solving skills and deepen your understanding of the frameworks and technologies involved.

For if you have time left and full of curiosity, you can try these bonus tasks:

1. Add a step to the frontend pipeline that runs a linter to check the code quality of the frontend project.

2. Add a step to the backend pipeline that gathers code coverage information and uploads it as an artifact.

3. Add a step to the frontend pipeline to host the build files on GitHub Pages.

4. Anything else you can think of that would be interesting to explore with the build pipelines.

<br/>
<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
