# HAYYAK App API

A .NET 9 Web API for dating-app members, using Entity Framework Core and SQLite.

## Run locally

Install the .NET 9 SDK. From the `API` directory, create the local database from the EF Core migrations and start the API:

```powershell
cd API
dotnet ef database update
dotnet watch run
```

The API listens at `https://localhost:5001`. The SQLite database is local and is intentionally not included in this repository.

## Members endpoints

- `GET /api/members` — list members
- `GET /api/members/{id}` — get a member by ID

