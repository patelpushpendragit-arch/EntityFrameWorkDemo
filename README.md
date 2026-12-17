# Employee CRUD — .NET Core MVC Clean Architecture

A minimal but complete Clean Architecture solution for managing an `Employee` (Id, Name, DepartmentName, Salary).

## Layers & Dependency Direction

```
CleanArchitectureDemo.Web            (ASP.NET Core MVC: Controllers, Views)
        │  depends on
        ▼
CleanArchitectureDemo.Application    (DTOs, Interfaces, Services / business logic)
        │  depends on
        ▼
CleanArchitectureDemo.Domain         (Employee entity — no dependencies at all)
        ▲  implements Application's interfaces
        │
CleanArchitectureDemo.Infrastructure (EF Core DbContext, Repository implementation)
```

Key rule: **dependencies point inward.** Domain knows nothing about anyone.
Application defines `IEmployeeRepository` but never implements it — Infrastructure does.
Web only talks to `IEmployeeService`; it never references EF Core directly.

## Project Responsibilities

| Project | Contains |
|---|---|
| `Domain` | `Employee` entity (plain POCO) |
| `Application` | `EmployeeDto`, `IEmployeeRepository`, `IEmployeeService`, `EmployeeService` (business logic + DTO↔entity mapping) |
| `Infrastructure` | `AppDbContext` (EF Core), `EmployeeRepository` (implements `IEmployeeRepository`), DI registration |
| `Web` | `EmployeeController` (full CRUD actions), Razor views (Index/Create/Edit/Details/Delete), `Program.cs` |

## Running it

1. **Prerequisites**: .NET 8 SDK, SQL Server / LocalDB (or swap the provider — see below).
2. Update the connection string in `CleanArchitectureDemo.Web/appsettings.json` if needed.
3. From the solution root:
   ```bash
   dotnet restore
   dotnet tool install --global dotnet-ef   # if you don't have it
   cd CleanArchitectureDemo.Web
   dotnet ef migrations add InitialCreate -p ../CleanArchitectureDemo.Infrastructure -s .
   dotnet ef database update -p ../CleanArchitectureDemo.Infrastructure -s .
   dotnet run
   ```
4. Browse to `https://localhost:<port>/Employee`.

### Using SQLite or In-Memory instead of SQL Server
In `CleanArchitectureDemo.Infrastructure/DependencyInjection.cs`, swap:
```csharp
options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
```
for:
```csharp
options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));
// or, for quick testing with no persistence:
options.UseInMemoryDatabase("EmployeeDb");
```
(and add the matching `Microsoft.EntityFrameworkCore.Sqlite` / `.InMemory` NuGet package to the Infrastructure `.csproj`).

## CRUD Endpoints (EmployeeController)

| Verb | Route | Action |
|---|---|---|
| GET | `/Employee` | List all employees |
| GET | `/Employee/Details/{id}` | View one employee |
| GET/POST | `/Employee/Create` | Create form / submit |
| GET/POST | `/Employee/Edit/{id}` | Edit form / submit |
| GET/POST | `/Employee/Delete/{id}` | Delete confirmation / submit |

## Why this structure?

- **Testability** — `EmployeeService` can be unit tested against a mocked `IEmployeeRepository` with no database.
- **Swappable persistence** — replace EF Core/SQL Server with Dapper, MongoDB, etc., by only touching `Infrastructure`.
- **Swappable UI** — the same `Application` layer could back a Web API or Blazor front end instead of MVC.
- **Separation of concerns** — validation attributes live on the DTO (Application), not the Domain entity, keeping the entity clean of UI/framework concerns.
