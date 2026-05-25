# Blazor Web App with gRPC and Clean Architecture

This repository demonstrates how to implement and consume a high-performance gRPC API within a .NET Blazor Web App (using the Auto render mode). The solution is organized following the principles of Clean Architecture.
Read the full tutorial on Medium:
https://medium.com/@khuloud.abdulkarim/implement-grbc-in-blazor-project-835dbc36213b

## Project Structure

The solution is divided into the following projects:
* **BlazorApp.Infrastructure**: Contains the `AppDbContext`, the `Employee` entity model, and uses the `Bogus` package to seed the database.
* **BlazorApp.Repositories**: Implements the Repository pattern for data access logic.
* **BlazorApp.Shared**: Contains the `EmployeeViewModel` shared between the client and server projects.
* **BlazorWeb.GrpcService**: Acts as gRBC server.
* **BlazorWeb.GrpcService.Client**: Acts as gRBC client.
* **BlazorApp (Client/Server)**: The Blazor UI application configured to communicate with the gRPC service.

## Getting Started

### Prerequisites
* .NET 10.0 SDK.
* An IDE (Visual Studio, JetBrains Rider, or VS Code)

### How to Run

1. **Configure Startup Projects**: ensure **BlazorWeb.GrpcService** starts alongside your Blazor Web App.
2. **Verify Port Configurations**: Ensure the port number configured in the client service matches the specific value defined in the `launchSettings.json` file of the `BlazorWeb.GrpcService` project.
3. **Build and Run**: Run the solution. The application will initially run on Blazor Server while downloading the WebAssembly project in the background, smoothly transitioning once complete.

*Note: If you encounter build issues, verify that the **Build Action** for the `employees.proto` file is explicitly set to **Protobuf compiler** in the file properties.*

## Contributing
Feel free to open an issue or submit a pull request if you have any suggestions to improve the implementation.
