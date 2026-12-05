# ForViolka

An ASP.NET Core (.NET 10) API for reading upcoming appointments from PostgreSQL.

## Local setup

Create an empty PostgreSQL database and set the connection string in .NET user
secrets. Replace the sample database name, user and password with local values.

```sh
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Host=localhost;Database=for_violka;Username=your_user;Password=your_password' --project for_violka
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update --project for_violka -- --environment Development
dotnet run --project for_violka
```

For deployment, set `ConnectionStrings__DefaultConnection` through the host's
secret configuration. The first migration is intended for a new database.
Back up any pre-existing database with an `Appointments` table and check its
schema and migration history before applying it.

## API

- `GET /api/appointments?specialty=Cardiology&limit=10` returns non-cancelled
  appointments at or after the current UTC time, ordered by date and ID.
  The specialty is optional and matched exactly after trimming. The default
  limit is 10; the maximum is 50. The response omits patient names.
- `GET /openapi/v1.json` serves the OpenAPI document in Development only.

The endpoint does not authenticate callers. Use test data or keep it on a trusted
network; add authentication and authorization before using real patient records
on a shared or public deployment.
