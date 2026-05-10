# Bearing Management API

.NET 9 Web API for bearing inventory (CRUD) with EF Core + SQLite + Swagger.

## 1) How to run the application

```bash
dotnet restore
dotnet build
dotnet run 
```

After start:
- Swagger UI: `http://localhost:*****/swagger`

## 2) Setup steps (EF Core / database)

- Database engine: SQLite (`bearings.db` file).
- This project uses `Database.EnsureCreated()` on startup, so no manual migration command is required.
- First run automatically creates DB and table schema.

## 3) Architecture rationale

The project uses a lightweight clean architecture structure in one API project:

- `Domain` - entities (`Bearing`)
- `Application` - DTO/contracts, interfaces, service logic
- `Infrastructure` - EF Core `DbContext`, repositories, JWT token service
- `Controllers` - HTTP endpoints

Why this approach: it keeps responsibilities separated (API, business logic, data access) but avoids unnecessary complexity for a small CRUD assignment.
