# HostFileManager

![https://i.imgur.com/qEw6174.png](https://i.imgur.com/qEw6174.png)

## Project Overview

This is a C# .NET 8 project that uses Avalonia UI to create a cross-platform desktop application for managing the system's hosts file. The application allows users to view, add, and edit host entries in a user-friendly interface. The project is structured into two main parts:

*   **HostFileManager**: A .NET library project that contains the core application logic, UI views, and view models. It uses the Model-View-ViewModel (MVVM) pattern. The UI is built with Avalonia and includes views for the main window.
*   **HostFileManager.Desktop**: A .NET executable project that serves as the entry point for the desktop application. It references the `HostFileManager` project and is configured to run on Windows, with a note that it can be adapted for macOS and Linux.

The application reads the hosts file from the appropriate system directory (`/etc/hosts` on Unix-like systems, and `drivers\etc\hosts` on Windows), displays the entries in a grid, and allows for editing and saving changes back to the file. It requires administrative privileges to save changes to the hosts file.

## Building and Running

To build and run this project, you will need the .NET 8 SDK.

### Building

You can build the solution using the `dotnet build` command:

```bash
dotnet build
```

### Running

To run the desktop application, execute the `run` command on the `HostFileManager.Desktop` project:

```bash
dotnet run --project HostFileManager.Desktop/HostFileManager.Desktop.csproj
```

**Note:** To save any changes to the hosts file, the application must be run with administrative or root privileges.

*   **On Windows**: Run your terminal (e.g., PowerShell, Command Prompt) as an Administrator.
*   **On Linux/macOS**: Use `sudo` to run the application:
    ```bash
    sudo dotnet run --project HostFileManager.Desktop/HostFileManager.Desktop.csproj
    ```

## Development Conventions

*   **MVVM Pattern**: The project follows the Model-View-ViewModel (MVVM) pattern.
    *   **Models**: Located in `HostFileManager/Models`, defining the data structures (e.g., `HostEntry`).
    *   **Views**: Located in `HostFileManager/Views`, defining the UI layout in `.axaml` files.
    *   **ViewModels**: Located in `HostFileManager/ViewModels`, containing the UI logic and state.
*   **Services**: Business logic that is not directly tied to the UI is encapsulated in services, such as the `HostFileService` for handling file operations.
*   **Dependencies**: The project uses `Directory.Packages.props` to manage NuGet package versions centrally. Key dependencies include:
    *   **Avalonia**: A cross-platform UI framework.
    *   **Avalonia.ReactiveUI**: For integrating ReactiveUI with Avalonia.
*   **Coding Style**: The code is written in C# and follows standard .NET coding conventions.
