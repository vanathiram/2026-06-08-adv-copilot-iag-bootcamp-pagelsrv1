# Lab 0.1 - Pre-Flight Checklist ✈ Setting up Development Environment

It's your first day on the Wright Brothers team. The lead developer has sent you a link to the Wright Brothers project repository along with instructions to run the project locally using a **GitHub Codespace**.

## Estimated time to complete

- 10 min

## Learning Objectives

- Getting familiar with GitHub Codespace
    - Set up a Codespace for your repository with specific extensions and configurations.
        - Step 1: What is a codespace?
        - Step 2: Create a codespace for repository

- Verify Copilot Functionality

You are now ready to work on the exercises in these workshops.

## Setting up Development Environment

If you have not already set up your development environment, you can follow the instructions below to set up a Codespace for your repository. You can choose either option to complete the exercises in this workshop.

## Using GitHub Codespace

### What is a codespace?

GitHub Codespaces is a feature that allows you to code directly in the browser. It provides a cloud-hosted development environment that you can access from anywhere, offering a fully featured setup to develop, build, and debug your applications. Since it is based on Visual Studio Code, you get all the powerful features of VS Code, including extensions, IntelliSense, and debugging.

- Each Codespace is hosted in a Docker container on a virtual machine, with options ranging from 2 to 32 cores, 8 to 64 GB RAM, and 32 to 128 GB storage. By default, Codespaces use an Ubuntu Linux image with common languages and tools, but you can customize it with any Linux distribution to meet your specific needs.

### Create a codespace in your repository 💻

- First, we are going to create a Codespace that you will use throughout this workshop.

- Locate the `Code` tab near the top menu.

- Click the green `Code` button, then click on `Codespaces`, click the `+`, (create a codespace on main).

<img src="../../Images/screenshot-codespace-setup.png" width="700">

Your Codespace is being created. After a few minutes, you will be able to see your Codespace in the browser.

### Congratulations you've made it to the end! &#9992;

## Optional: Cloning the Repo

You may clone the repo instead of using a Codespace. This is recommended only when Codespaces are not an option or will not work.

**Clone the Repository:**

- Open your terminal.
- Create a local working folder and navigate into it:

    ```bash
    mkdir MyLocalFolder
    cd MyLocalFolder
    ```

- Clone the repository and navigate into the project directory:

    ```bash
    git clone https://github.com/YourRepository.git
    cd Copilot-Advanced-Workshop
    ```

> [!NOTE]
> Replace **https://github.com/YourUsername/YourRepository.git** with the actual URL of your repository. You can find the URL by clicking on the green Code button on your repository page.

#### Open the Repository in Visual Studio Code

- Open Visual Studio Code.

- Go to File > Open Folder and select the cloned repository folder.

## Verify Copilot Functionality: Say Hello to Copilot

- Click on the Copilot Chat icon open the chat.

- Type `Hello` and press `Enter` to interact with Copilot.

## Goal
By the end of this lab, you will be familiar with GitHub Codespaces and GitHub Copilot.

## Hints

Before starting off we'd like to give you some hints to help you get in flight quickly:

- Use the `/help` command to get a list of available commands in GitHub Copilot Chat.
- When talking to Copilot use `#...` to pass relevant context. E.g. `#file` or `#editor`.

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
