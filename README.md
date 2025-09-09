# .NET 5 CRUD Application with GCP

This project is a .NET 5 based CRUD application that utilizes a Microsoft SQL database managed by Google Cloud Platform (GCP). The application is structured to support microservices-based deployment on GCP.

## Project Structure

The project is organized into several directories:

- **src**: Contains the source code for the application.
  - **Api**: The backend API for handling CRUD operations.
    - **Controllers**: Contains controllers for managing user-related requests.
    - **Models**: Contains data models representing the application's entities.
    - **Services**: Contains business logic for user management.
    - **Program.cs**: Entry point of the application.
    - **Startup.cs**: Configures services and middleware for the API.
  - **Data**: Contains the database context and migrations.
    - **ApplicationDbContext.cs**: Manages the database connection and entity sets.
    - **Migrations**: Contains migration files for database schema changes.
  - **WebUI**: The frontend user interface for the application.
    - **Pages**: Contains Razor pages for user interaction.
    - **wwwroot**: Contains static files such as CSS and JavaScript.
    - **Startup.cs**: Configures services and middleware for the web UI.
  - **Shared**: Contains shared constants used throughout the application.

- **docker**: Contains Docker configuration files for building and running the application in containers.
  - **Dockerfile.api**: Instructions for building the API Docker image.
  - **Dockerfile.webui**: Instructions for building the web UI Docker image.
  - **docker-compose.yml**: Defines services for running the application using Docker Compose.

- **k8s**: Contains Kubernetes deployment configurations for the application.
  - **api-deployment.yaml**: Deployment configuration for the API service.
  - **webui-deployment.yaml**: Deployment configuration for the web UI service.
  - **mssql-deployment.yaml**: Deployment configuration for the MS SQL database.

- **.gitignore**: Specifies files and directories to be ignored by version control.

- **dotnet-crud-gcp-app.sln**: Solution file for the .NET application.

## Setup Instructions

1. **Clone the Repository**: Clone this repository to your local machine.
2. **Install Dependencies**: Navigate to the `src` directory and run the following command to restore the dependencies:
   ```
   dotnet restore
   ```
3. **Configure Database**: Set up your MS SQL database on Google Cloud Platform and update the connection string in `ApplicationDbContext.cs`.
4. **Run Migrations**: Apply the database migrations using the following command:
   ```
   dotnet ef database update
   ```
5. **Run the Application**: Start the application by running:
   ```
   dotnet run --project src/Api
   ```
   and for the web UI:
   ```
   dotnet run --project src/WebUI
   ```

## Deployment

This application is designed for microservices-based deployment on Google Cloud Platform. Use the provided Docker and Kubernetes configurations to deploy the application in a cloud environment.

## Usage

Once the application is running, you can access the web UI to perform CRUD operations on user entities. The API can also be accessed directly for programmatic interactions.

## License

This project is licensed under the MIT License.