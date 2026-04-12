# GameLauncher - ICS Project

## Introduction
This project is a game launcher application (similar to Steam, Epic Games, or EA app) developed as part of the ICS course. The application allows users to browse various game titles and manage them within their personal libraries. 

The project is currently in **Phase 2** (Repositories and Mapping), focusing on business logic, data persistence, and automated testing.

## Project Structure
The solution follows a layered architecture to ensure separation of concerns and maintainability:

* **`GameLauncher.DAL` (Data Access Layer):** * Handles persistent data storage using SQLite and Entity Framework Core (Code First).
    * Contains entity definitions, `DbContext`, and database migrations.
    * Implements the Repository pattern to encapsulate database access.
* **`GameLauncher.BL` (Business Layer):** * Contains the core business logic and service facades.
    * Maps database entities to DTOs/Models to ensure entities are not leaked to the presentation layer.
    * Implements filtering, sorting, and searching logic performed at the database level.
* **`GameLauncher.DAL.Tests`:** * Contains automated unit and integration tests to verify the functionality of the data layer.
* **`docs`:** * Stores project documentation, including the generated ER diagram and UI wireframes.

## Data Model
The application implements the following core entities as required by the assignment:
* **Game Title:** Name, description, PEGI rating, and studio.
* **Library:** Collections of game titles belonging to a specific user.
* **User:** User profile information including username and email.

## Getting Started

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
* A C# compatible IDE (Visual Studio, JetBrains Rider, or PyCharm with plugins)
* EF Core tools: `dotnet tool install --global dotnet-ef`

### Installation
1.  Clone the repository.
2.  Navigate to the solution folder.
3.  Restore NuGet packages:
    ```bash
    dotnet restore
    ```
4.  Apply database migrations to create the local SQLite database:
    ```bash
    dotnet ef database update --project GameLauncher.DAL
    ```

## Build and Test
We use **Azure Pipelines** for Continuous Integration. Every push to the main branch triggers an automatic build and test execution.

To run tests locally:
```bash
dotnet test