# TaskManager.Api - Minimal Jira-like Web API (ASP.NET Core)

## What's included
- ASP.NET Core 9 Web API project scaffold
- EF Core with PostgreSQL
- JWT Authentication
- Controllers: Auth, Projects, Issues, Comments, Attachments, Activity
- Services with basic implementations
- File upload to `wwwroot/uploads/{issueId}`
- Swagger enabled in Development

## Prerequisites
- .NET 9 SDK installed
- PostgreSQL server running (or update connection string in `appsettings.json`)

## How to run
1. Ensure PostgreSQL is running
2. Update the connection string in `appsettings.json` if needed
3. Open terminal in `TaskManagerApi` folder
4. Run:
   ```
   dotnet restore
   dotnet ef database update
   dotnet run
   ```
5. Swagger UI available at `http://localhost:5000/swagger` (or printed URL)

## Database Configuration
Default connection string expects:
- Host: localhost
- Port: 5432
- Database: taskmanager
- Username: postgres
- Password: postgres

Update the `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your PostgreSQL configuration.

## Notes
- This is a minimal, opinionated scaffold ready to be extended.
- Password hashing here is simplified for demo; replace with production-secure approach for real use.
- Change `Jwt:Key` in `appsettings.json` for production.
- The application will automatically run migrations on startup.
