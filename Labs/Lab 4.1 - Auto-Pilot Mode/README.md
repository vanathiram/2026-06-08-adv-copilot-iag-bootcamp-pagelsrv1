# Challenge 1 - Auto-Pilot Mode: Automated builds for the application

After finishing up the frontend changes locally on your machine, you are wondering how these changes will be deployed to the production website. When you ask your team members about this, they will tell you that they just build the frontend locally, created a zip file and uploaded it to the server, exactly like the deployment manual describes. You are not satisfied with this manual process, because it's prone to errors and takes at least 1 hour to complete everytime the team wants to deploy a new version of the application. You are confident that GitHub Copilot can help you automate this process.

## Learning objectivesAuto-Pilot Mode

- Use GitHub Copilot to explain the goal of automatically building the frontend and backend projects.
- Use GitHub Copilot to explain rules for GitHub Actions.
- Use GitHub Copilot to create a GitHub Actions workflow for automating the build process.
- Understand how to integrate automated tests into the GitHub Actions workflow to ensure code quality before deployment.
- Learn how to set up continuous deployment to automatically deploy successful builds to the production server.


## Task 0: Aerial Surveillance

This workshop is focused on learning how to use GitHub Copilot. If you are new to coding or the technology stack, start by exploring the project to understand its structure and components, as outlined in this task. If you already know how to approach the problem by yourself, you can skip this task and move to the next one.

//TODO, refer back to the module and add the actual task with some hints and expert solution


## Task 1
Create a build and testing pipeline for the backend application that installs dependencies, builds the backend project, and runs the tests. Consider how to integrate automated tests into the GitHub Actions workflow to ensure code quality before deployment and explore setting up continuous deployment to automatically deploy successful builds to the production server.


<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

//TODO: Randy look at the TODO's

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to use `GitHub Actions` or a pipeline tool of your choice to create a build pipeline for the backend project.

> [!NOTE]
> Preferably, use GitHub Actions as it is integrated with GitHub and you can see the build pipeline. Feel free to experiment with other pipeline tools as well.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure to commit the `.github/workflows` directory to the `main` branch. Visit the Actions tab in your GitHub repository to see the build pipeline in action.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

<details>
  <summary>Click to open Solution</summary>

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  @workspace Create a build pipeline for the backend application. The build pipeline should do the following:
  - Install dependencies
  - Build the backend project
  - Run the tests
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
          dotnet-version: '8.0.x'

      - name: Restore dependencies
        run: dotnet restore wright-brothers-backend/WrightBrothersApi.sln

      - name: Build the project
        run: dotnet build --no-restore wright-brothers-backend/WrightBrothersApi.sln

      - name: Run tests
        run: dotnet test --no-build wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj
  ```

> [!NOTE]
> GitHub Copilot managed to create this pipeline by reading the README.md file of the backend project, to analyse it's a .NET 8.0 project and the information about building and testing the project.

- Create a new file `.github/workflows/backend-pipeline.yaml` with the suggested YAML file in the root of your repository.

- Make sure to commit the `.github/workflows` directory to the `main` branch.

- Open the terminal and run the following command to push the changes to the remote repository:

  ```bash
  git add .github/workflows/backend-pipeline.yaml
  git commit -m "Add backend build pipeline"
  git push origin main
  ```

- Visit the Actions tab in your GitHub repository to see the build pipeline in action.

- Go to url `https://github.com/Technical-Bootcamp/<Your_repository>/actions`

Replace `<Your_repository>` with the name of your repository.

- You should now see an overview of all the workflows that have been run, including the backend build pipeline.

//TODO Screenshot of this page

</details>

<br/>

---

<br/>


## Task 2

In this task, you will create another build pipeline for the frontend application. This pipeline contain some additional steps compared to the backend pipeline, like uploading the build files as an artifact and deploying it to GitHub Pages.

Create a build pipeline for the frontend application using GitHub Copilot. The build pipeline should do the following:
- Install dependencies
- Build the frontend project for production
- Run the tests
- Upload the build files as an artifact to the pipeline
- Deploying it to GitHub Pages

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.


//TODO Hints can be better

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to use `GitHub Actions` or a pipeline tool of your choice to create a build pipeline for the frontend project.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- GitHub Copilot will suggest to create a `.github/workflows` directory with a YAML file in it.

- Make sure to commit the `.github/workflows` directory to the `main` branch. 

- Visit the `Actions tab` in your `GitHub repository` on `www.github.com` to see the build pipeline in action.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- To see the build artifacts, click on the latest build in the Actions tab and download the artifacts.

</details>

<details>
  <summary>Click to open Hint 4</summary>

- Hint about GitHub Pages

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

<details>
  <summary>Click to open Solution</summary>

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  @workspace Create a build pipeline for the frontend application. The build pipeline should do the following:
  - Install dependencies
  - Build the frontend project for production
  - Run the tests
  - Upload the build files as an artifact to the pipeline
  - Deploying it to GitHub Pages
  ```

- GitHub Copilot will suggest the following YAML file:

  ```yaml
  name: Frontend Build and Deploy

  on:
    push:
      branches:
        - main

  jobs:
    build:
      runs-on: ubuntu-latest

      steps:
        - name: Checkout repository
          uses: actions/checkout@v2

        - name: Set up Node.js
          uses: actions/setup-node@v2
          with:
            node-version: '18'

        - name: Install dependencies
          run: npm install
          working-directory: wright-brothers-frontend

        - name: Build the project for production
          run: npm run build:prod
          working-directory: wright-brothers-frontend

        - name: Run tests
          run: npm run test-ct
          working-directory: wright-brothers-frontend

        - name: Upload build artifacts
          uses: actions/upload-artifact@v2
          with:
            name: build-artifacts
            path: wright-brothers-frontend/dist

        - name: Deploy to GitHub Pages
          uses: peaceiris/actions-gh-pages@v3
          with:
            github_token: ${{ secrets.GITHUB_TOKEN }}
            publish_dir: wright-brothers-frontend/dist
  ```

- Create a new file `.github/workflows/frontend-pipeline.yaml` with the suggested YAML file in the root of your repository.

- Make sure to commit the `.github/workflows` directory to the `main` branch.

- Open the terminal and run the following command to push the changes to the remote repository:

  ```bash
  git add .github/workflows/frontend-pipeline.yaml
  git commit -m "Add frontend build pipeline"
  git push origin main
  ```

- Visit the Actions tab in your GitHub repository to see the build pipeline in action.

- Go to url `https://github.com/Technical-Bootcamp/<Your_repository>/actions`

Replace `<Your_repository>` with the name of your repository.

- You should now see an overview of all the workflows that have been run, including the backend build pipeline.

//TODO Screenshot of this page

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

3. Anything else you can think of that would be interesting to explore with the build pipelines.

<br/>
<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
