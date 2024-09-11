# Lab 0.1 - Pre-Flight Checklist ✈ Setting up Development Environment

It's your first day on the Wright Brothers team. The lead developer has sent you a link to the Wright Brothers project repository along with instructions to run the project locally using a **GitHub Codespace** or **Docker Container**.

## Estimated time to complete

- 10 min

## Learning Objectives

- Getting familiar with GitHub Codespace
    - Set up a Codespace for your repository with specific extensions and configurations.
        - Step 1: What is a codespace?
        - Step 2: Create a codespace for repository

- Getting familiar with Docker Container
    - Set up a Docker Container for your repository with specific extensions and configurations.
        - Step 1: What is a Docker container?
        - Step 2: Create a Container locally for repository

- Verify Copilot Functionality

You are now ready to work on the exercises in these workshops.

## Setting up Development Environment

If you have not already set up your development environment, you can follow the instructions below to set up a Codespace or Docker Container for your repository. You can choose either option to complete the exercises in this workshop.

## Using GitHub Codespace

### What is a codespace?

GitHub Codespaces is a feature that allows you to code directly in the browser. It provides a cloud-hosted development environment that you can access from anywhere, offering a fully featured setup to develop, build, and debug your applications. Since it is based on Visual Studio Code, you get all the powerful features of VS Code, including extensions, IntelliSense, and debugging.

- Each Codespace is hosted in a Docker container on a virtual machine, with options ranging from 2 to 32 cores, 8 to 64 GB RAM, and 32 to 128 GB storage. By default, Codespaces use an Ubuntu Linux image with common languages and tools, but you can customize it with any Linux distribution to meet your specific needs.

### Create a codespace in your repository 💻

- First, we are going to create a Codespace that you will use throughout this workshop.

- Locate the repository by replacing `[workshopname]-[yourhandle]` in the URL below with your information.

    - `https://github.com/Technical-Bootcamp/[workshopname]-[yourhandle]`.

- Locate the `Code` tab near the top menu.

- Click the green `Code` button, then click on `Codespaces`, click the `+`, (create a codespace on main).

<img src="../../Images/screenshot-codespace-setup.png" width="700">

Your Codespace is being created. After a few minutes, you will be able to see your Codespace in the browser.

## Using Docker Container

### What is a Docker container?

Docker is a platform that allows you to develop, ship, and run applications in containers. Containers are lightweight, standalone, and executable packages that include everything needed to run an application: code, runtime, system tools, libraries, and settings. Containers isolate applications from each other and from the underlying infrastructure, ensuring that they run consistently in any environment.

### Create a Docker Container Locally for Repository 💻

- First, we are going to create a Docker Container that you will use throughout this workshop.

**Ensure Prerequisites:**

- **Docker**: Make sure Docker is installed and running on your local machine. You can download it from [Docker's official site](https://www.docker.com/).

- **Visual Studio Code**: Install Visual Studio Code from [VS Code's official site](https://code.visualstudio.com/).

- **Remote - Containers Extension**: Install the **Dev Containers** extension in Visual Studio Code. You can find it in the [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).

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

- Open the Folder in a Dev Container:

    - Click on the **Dev Container** button in the left panel of Visual Studio Code or Green **Remote Development** icon in the bottom left corner.

    - Select **Open Folder in Container**.
        - Choose the repository folder you cloned, **Copilot-Advanced-Workshop**.

    - The container is being built and started. This process may take a few minutes, so thank you for your patience!

#### Configuration Files Overview

- **.devcontainer.json**. This file defines the container configuration, including the Dockerfile to use, post-create commands, and VS Code settings.

- **Dockerfile**. This file specifies the base image and additional tools like Node.js and Python to install in the container.

#### Post-Create Steps

- Once the container is built and running, the postCreateCommand defined in **.devcontainer.json** will execute:

```bash
cd wright-brothers-frontend && npm install && npx playwright install-deps && npx playwright install
```

> [!NOTE]
> The Dev Container extension will build the container based on the Dockerfile in the repository. This process may take a few minutes, so thank you for your patience!

#### Access the Application

- Ports defined in forwardPorts will be forwarded to your local machine, allowing you to access the application running in the container via localhost.


## Task 5: Verify Copilot Functionality: Say Hello to Copilot

- Click on the Copilot icon on the left side of the screen to open the chat.

<img src="../../Images/screenshot-githubchatIcon.png" width="300">

- Type `Hello` and press `Enter` to interact with Copilot.


## Goal
By the end of this lab, you will be familiar with GitHub Codespaces or Docker Containers and GitHub Copilot.

## Hints

Before starting off we'd like to give you some hints to help you get in flight quickly:

- Use the `/help` command to get a list of available commands in GitHub Copilot Chat.
- When talking to Copilot use `#...` to pass relevant context. E.g. `#selection` or `#file` or `#editor`.

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
