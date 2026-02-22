Postgres for local development (docker)

This project includes a docker-compose file to start a local Postgres instance and an init script that creates the `playersdb` database and `players_user` account.

Start Postgres with Docker Compose (from src/PlayersApi):

```powershell
cd src\PlayersApi
docker compose up -d
```

Environment variables the app reads (overrides appsettings.json):
- ConnectionStrings__PlayersDatabase — e.g. `Host=localhost;Database=playersdb;Username=players_user;Password=secret;Pooling=true`

Create & apply EF Core migrations (from src/PlayersApi):

```powershell
cd src\PlayersApi
# set the connection string to the container instance (local postgres published on 5432)
$env:ConnectionStrings__PlayersDatabase = "Host=localhost;Database=playersdb;Username=players_user;Password=secret;Pooling=true"

# create a migration (only once)
dotnet ef migrations add InitialPostgresMigration --project .\PlayersApi.csproj --startup-project .\PlayersApi.csproj

# apply migrations to create tables
dotnet ef database update --project .\PlayersApi.csproj --startup-project .\PlayersApi.csproj
```

Run the app:

```powershell
# ensure env var is set
$env:ConnectionStrings__PlayersDatabase = "Host=localhost;Database=playersdb;Username=players_user;Password=secret;Pooling=true"
# run the API
dotnet run --project .\PlayersApi.csproj
```

Notes:
- The init SQL creates `playersdb` and `players_user` with password `secret` and creates a simple `Players` table as a placeholder. EF Core migrations will normally manage the schema; adjust or remove the placeholder table if you want EF-only schema management.
- Don't commit production credentials. Use docker secrets or environment variables for real deployments.
