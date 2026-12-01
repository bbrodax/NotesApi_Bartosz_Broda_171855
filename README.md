# NotesApi
ASP.NET Core 8 REST API for authenticated, user-owned notes. Register POST /register, login POST /login (returns JWT JSON string), CRUD /notes. SQLite + EF Core migrations.

## Run
Visual Studio: open NotesApi.csproj, restore packages, run.

Swagger: /swagger

Authorization: use JWT Bearer token from login for /notes.

Database migrations are applied on startup via `Database.Migrate()`.
