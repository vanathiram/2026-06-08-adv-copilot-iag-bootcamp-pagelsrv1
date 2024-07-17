# Wright Brothers API

Welcome to the Wright Brothers API project! This document provides you with all the necessary information to get started with running and understanding the project.

## Getting Started

To run the Wright Brothers API, you'll need to have .NET 7.0 installed on your machine. Follow these steps to get the project up and running:

1. **Clone the Repository**: First, clone the repository to your local machine using Git.

    ```sh
    git clone <repository-url>
    ```

2. **Navigate to the Project Directory**: Change into the project directory.

    ```sh
    cd wright-brothers-api/WrightBrothersApi
    ```

3. **Restore Dependencies**: Restore the project dependencies.

    ```sh
    dotnet restore
    ```

4. **Run the Project**: Start the project.

    ```sh
    dotnet run
    ```

The API should now be running locally on your machine. You can access it by navigating to `http://localhost:1903` in your web browser.

## Tools and Technologies Used

This project makes use of several tools and technologies:

- **.NET 7.0**: The project is built using the .NET 7.0 framework, which provides a robust platform for developing high-performance web applications.

- **Swagger**: Swagger has been integrated to automatically generate an OpenAPI document for the API. This allows for easy testing and exploration of the API endpoints. You can access the Swagger UI by navigating to `/swagger` on your running API instance.

- **Health Checks**: The project includes health checks to monitor the health of the application, including database connectivity. If the SQL Server is not available, the project will report as unhealthy.

- **Docker**: For containerization, the project includes a Dockerfile located in the `.devcontainer` directory. This allows for easy deployment and scaling of the application.

- **GitHub Actions**: The project is configured to use GitHub Actions for continuous integration and deployment, ensuring that every change is automatically built, tested, and deployed.

- **ESLint**: For the frontend part of the project, ESLint is used to enforce coding standards and catch common coding errors.

## Contributing

We welcome contributions! Please read the `CONTRIBUTING.md` file for guidelines on how to contribute to the project.

## License

This project is licensed under the MIT License - see the `LICENSE` file for details.