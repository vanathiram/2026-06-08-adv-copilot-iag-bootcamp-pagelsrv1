# Lab 2.1 - Operational Coverage ✈ Configuring Test Coverage with GitHub Copilot

In your previous project, you focused heavily on testing and ensured at least 80% code coverage. However, in your current project, you notice limited test coverage and feel uneasy about making changes without tests, fearing potential production issues. Despite the lead developer's focus on rapid feature delivery over testing, you decide to take the initiative and start writing tests using the existing testing framework. To better understand the current coverage and identify untested code, you seek help from GitHub Copilot to set up visual test coverage reporting.

## Estimated time to complete

- 20 min

## Learning objectives

- Configuring a new feature inside an existing project following steps provided by GitHub Copilot

- Use GitHub Copilot to help with no coding tasks

## Task 0: Aerial surveillance

In this Lab 2.1, you will use GitHub Copilot to Report on Test Coverage in the backend project. GitHub Copilot can help with understanding the concept of test coverage and why it is important. Also you can learn about tools and libraries that can be used to generate test coverage reports and display them in the browser.

Your task is to use GitHub Copilot to gather intelligence on test coverage concepts and tools that can be used to generate test coverage reports for a .NET project.

<br/>

---

<br/>

**Surveillance Intelligence Gathering**

Below you can find example questions that you can ask GitHub Copilot to help you get insights on test coverage concepts and tools:

<details>
  <summary>Click to open Surveillance Intelligence 1</summary>

- Open GitHub Copilot Chat and ask for insights on test coverage concepts and why it is important

```
What is test coverage and why is it important?
```

</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 2</summary>

- Open GitHub Copilot Chat and ask for insights on tools and libraries that are used to test the backend

```
@workspace what code testing tools are in place for the backend
```
</details>

<br/>

<details>
  <summary>Click to open Surveillance Intelligence 3</summary>

- Open GitHub Copilot Chat and ask for insights on tools and libraries that can be used to generate test coverage reports for a .NET project

```
What tools or libraries can I use to generate test coverage reports for a .NET project?
```

</details>

<br/>

---

<br/>

Now you know the importance of test coverage and how to generate test coverage reports for a .NET project. Let's move on to the next task.

<br/>



## Task 1: Gather coverage reporting for the backend project

Your task is to gather coverage reporting for the backend project and display the code coverage in the browser to see which parts of the code are not being tested.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot Chat how to get insights in code coverage in the backend project and how to display the code coverage in the browser

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure to run the tests with code coverage enabled, described by the steps provided by GitHub Copilot
  - Run Tests with Code Coverage Enabled. Ensure your testing framework is set up to include code coverage. Use specific flags or configuration files to enable coverage reports. For example, in Jest, you might add the `--coverage` flag in your test script. 

- How can I get insights into code coverage for my backend project?
  - Get Insights into Code Coverage. After running your tests with coverage enabled, examine the generated coverage reports. These reports will show which lines of code were executed during testing and which were missed. Use these insights to identify untested parts of your codebase and improve your tests accordingly.

- What tools or libraries can I use to display code coverage in the browser?
  - Tools or Libraries to Display Code Coverage in the Browser. Use tools like `Codecov`, `Coveralls`, or local tools like `lcov` to visualize code coverage in the browser. These tools can generate interactive HTML reports from your coverage data, making it easier to see which files and lines are covered.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- The code coverage output is saved to a folder in the project.

- You can use the following command to serve the code coverage report in the browser (if you have Python installed):

  ```sh
  python3 -m http.server --directory <code_coverage_directory>
  ```

- You can also open the `index.html` file in the browser to see the code coverage report

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

- Open GitHub Copilot Chat and ask for insights on code coverage for the backend project

```
@workspace how do I get insights on code coverage for my backend project and how do i display the code coverage in the browser?
```

- GitHub Copilot will provide a step by step guide that you can follow to gather coverage reporting for the WebApi project:

  1. Add a Code Coverage Tool: For a .NET project like your backend (`wright-brothers-backend/WrightBrothersApi/WrightBrothersApi.csproj`), you can use a tool like Coverlet. Coverlet is a cross-platform code coverage library for .NET, which can integrate with the test framework and generate coverage reports.

  2. Install Coverlet: You can add Coverlet to your project by adding a package reference to your test project file (`wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj`). Use the following command in your terminal:

     ```sh
     dotnet add wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj package coverlet.msbuild
     ```

  3. Run Tests with Coverage: After installing Coverlet, you can run your tests with coverage collection by using the following command:

     ```sh
     dotnet test wright-brothers-backend/WrightBrothersApi.Tests/WrightBrothersApi.Tests.csproj /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
     ```

     This command tells dotnet test to collect code coverage and output the results in the Cobertura format, which is compatible with many tools for further analysis and reporting.

  4. Generate a Coverage Report: To generate a human-readable report and serve it in the browser, you can use ReportGenerator. First, install ReportGenerator globally:

     ```sh
     dotnet tool install -g dotnet-reportgenerator-globaltool
     ```

  5. Convert Coverage Data and Serve: After running your tests with coverage collection, use ReportGenerator to convert the coverage data into an HTML report and then serve it using any simple HTTP server. For example:

     ```
     reportgenerator -reports:wright-brothers-backend/WrightBrothersApi.Tests/coverage.cobertura.xml -targetdir:coveragereport -reporttypes:Html
     ```

     Then, to serve the report, if you have Python installed, you can use:

     ```sh
     python3 -m http.server --directory coveragereport
     ```

     Or you can open the `index.html` file in the browser directly.

     Now visit the URL provided by the Python server (e.g., http://localhost:8000) to see the code coverage report in the browser.

    ### Summary
    <img src="../../Images/screenshot-coveragereport-1.png" width="500">

    ### Coverage
    <img src="../../Images/screenshot-coveragereport-2.png" width="500">

</details>

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
