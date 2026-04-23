# ITI System API

ASP.NET Core Web API project for managing core ITI entities, including students, departments, courses, and authentication.

## Tech Stack

- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core (SQL Server)
- ASP.NET Core Identity
- JWT Authentication
- AutoMapper
- Swagger (OpenAPI)

## Project Structure

- `ITI-System_API.sln`: Solution file
- `Day_02/ITISystemApi.csproj`: Main API project
- `Day_02/Controllers/`: API controllers
- `Day_02/Models/`: Domain models
- `Day_02/DTOs/`: Data transfer objects
- `Day_02/Data/`: DbContext and seeding
- `Day_02/Reposatoties/`: Repository and Unit of Work pattern
- `Day_02/Migrations/`: EF Core migrations

## Getting Started

1. Update the SQL Server connection string in `Day_02/appsettings.json`.
2. Restore dependencies:

```bash
dotnet restore
```

3. Apply migrations (if needed):

```bash
dotnet ef database update --project Day_02/ITISystemApi.csproj
```

4. Run the API:

```bash
dotnet run --project Day_02/ITISystemApi.csproj
```

5. Open Swagger UI at:

- `https://localhost:7183/swagger`
- `http://localhost:5062/swagger`

## Authentication

- JWT-based auth is enabled.
- Use the Auth endpoints to register/login and include the returned token as:

`Authorization: Bearer <token>`

## Main API Areas

- `AuthController`
- `StudentsController`
- `DepartmentController`
- `CourseController`
