MockZStore

MockZStore is a sample .NET application implementing a modular mock online store. The solution contains multiple projects organized under `src/` including APIs, domain modules, building blocks, and tests. It targets .NET 10.

Key projects
- `src/Apps/MockZStore.StoreManagmentApi` — main Store Management API
- `src/Modules/Identity` — identity endpoints and infrastructure
- `src/Modules/Inventory` — inventory services and endpoints
- `src/BuildingBlocks` — shared libraries (notifications, infrastructure, abstractions)

Prerequisites
- .NET 10 SDK (install from https://dotnet.microsoft.com/)
- Visual Studio 2022/2026 (recommended) or the `dotnet` CLI

Build and run (CLI)
From the repository root:
- Build: `dotnet build`
- Run a specific project: `dotnet run --project src/Apps/MockZStore.StoreManagmentApi`
- Run tests: `dotnet test`

Open in Visual Studio
- Open the solution file (`.sln`) in Visual Studio.
- Use Test Explorer to run tests and Output/Terminal panes for logs.

Configuration
- Local configuration files such as `appsettings.Development.json` are included for development but are ignored in source control by `.gitignore` where appropriate. Use environment variables or `dotnet user-secrets` for sensitive data.

Repository layout
- `src/` — application projects and modules
- `tests/` — unit and integration tests
