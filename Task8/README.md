# UniversityTasksDbFirstApi

ASP.NET Core Web API for the existing `TestDB` SQL Server database.

## Database

Run `drop.sql` first if you want a clean database, then run `create.sql`.

Connection string used by the API:

```json
"Server=localhost\\SQLEXPRESS;Database=TestDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

## Database-first scaffolding command

The project contains scaffold-style files under `Models/` and `Data/`. If the database schema changes, regenerate only those files:

```powershell
dotnet ef dbcontext scaffold `
  "Server=localhost\SQLEXPRESS;Database=TestDB;Trusted_Connection=True;TrustServerCertificate=True;" `
  Microsoft.EntityFrameworkCore.SqlServer `
  --context UniversityTasksDbContext `
  --context-dir Data `
  --output-dir Models `
  --no-onconfiguring `
  --force
```

Do not use EF Core migrations for this task. Keep custom code in `Controllers/`, `DTOs/`, `Services/`, and `ModelExtensions/`.
