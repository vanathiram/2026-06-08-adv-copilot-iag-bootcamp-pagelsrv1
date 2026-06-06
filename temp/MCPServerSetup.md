GitHub MCP server, PAT Generation Steps

## Prerequisites

To complete the hands-on labs, ensure you have the following:

### Required Software
- **Visual Studio Code** (Latest) – [Download here](https://code.visualstudio.com/)
- **GitHub Copilot Chat** - VS Code extension ([github.copilot-chat](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot-chat) v0.25.1 or later)
- **GitHub MCP Server** - VS Code extension for agentic workflows ([github.vscode-github-mcp](https://marketplace.visualstudio.com/items?itemName=github.vscode-github-mcp))
   - i.e. VSCode Extensions type "@mcp GitHub" to install.
- **Node.js** (v18 or later) – [Download here](https://nodejs.org/)
  - **npm** – Included with Node.js
- **Git** – [Download here](https://git-scm.com/install/)
- **.NET SDK (8.0 or later)** – [Download here](https://dotnet.microsoft.com/download)
  - Required to build and run ASP.NET Core applications (C# backend track)
- **C# Dev Kit** – VS Code extension ([ms-dotnettools.csdevkit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit))
  - Provides IntelliSense, debugging, and project management for C#

### Optional Software
- **REST Client** (by Huachao Mao) – VS Code extension for testing HTTP requests ([humao.rest-client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client))
- **Mermaid Preview** (by Mermaid OSS) – VS Code extension for previewing mermaid diagrams ([vstirbu.vscode-mermaid-preview](https://marketplace.visualstudio.com/items?itemName=vstirbu.vscode-mermaid-preview))
- **GitHub Pull Requests** - VS Code extension ([github.vscode-pull-request-github](https://marketplace.visualstudio.com/items?itemName=github.vscode-pull-request-github) 0.120.0 or later)

### GitHub MCP server, PAT Generation Steps

> [!IMPORTANT]
> The GitHub MCP server requires the use of a Personal Access Token (PAT). Be sure you have one created with the necessary scopes:
> - `repo` (Full control of private repositories)

To create a PAT:
1. Go to [GitHub Personal Access Tokens](https://github.com/settings/tokens)
2. Click **Generate new token** → **Generate new token (classic)**
3. Set a descriptive name, e.g., "MCP Server Token"
4. Set the expiration (e.g., 30 days)
5. Select the `repo` scope
6. Click **Generate token**
7. Copy the generated token and store it securely (you won't see it again)

### GitHub MCP server, Installation Steps

To install and connect the GitHub MCP server in VS Code, follow these steps:

1. Open the **Extensions** view

   * Press **Ctrl+Shift+X**.
   * In the search box, type **@mcp GitHub**.
   * Find **GitHub — Official GitHub MCP Server** and click **Install**.

2. Approve the authentication prompt

   * You will see a dialog, “The MCP Server Definition ‘github/github-mcp-server’ wants to authenticate to GitHub.”
   * Click **Allow**.

3. Pick your GitHub account

   * A quick pick appears asking which account to use.
   * Select your account, for example **PagelsR**.
   * VS Code will finish connecting the server.

4. Verify the server is running

   * Press **Ctrl+Shift+P** (Windows) or **Cmd+Shift+P** (Mac) to open the Command Palette.
   * Type **MCP: List Servers**, then press **Enter**.
   * In the list, confirm **github/github-mcp-server** shows **Running**.

5. Enable the server in Copilot Chat tools

   * Open the **GitHub Copilot Chat** panel.
   * Click the **Tools** icon at the bottom right of the chat window. It opens the **Configure Tools** picker.
   * In the list, find **MCP Server: github/github-mcp-server** and make sure it is **checked**.
   * Click **OK** to save.

You are set. If **github/github-mcp-server** does not show as Running, run **MCP: List Servers** again, or reload the window with **Developer: Reload Window**, then repeat step 5 to confirm the tool is checked.

> [!NOTE]
> The GitHub MCP server enables advanced agentic workflows including issue creation, pull request management, and automated code review directly from VS Code. It's required for Exercises (8-11) in both Movie Explorer and Recipe Finder labs.
