# dTRA Backend (.NET + PostgreSQL)

A rewrite of the Spring Boot backend from
[Die-Totale-Rezepte-App-Backend](https://github.com/arabbitplays/Die-Totale-Rezepte-App-Backend)
using ASP.NET Core, Entity Framework Core, and PostgreSQL.

The HTTP API is kept compatible with the existing Angular frontend:

- backend: `http://localhost:8081`
- frontend CORS origins: `http://localhost:8080`, `http://dtra-frontend:8080`
- HTTP Basic authentication for creating/updating items and recipes
- shopping list remains in memory, as in the original application

## Why PostgreSQL JSON columns?

Relational data is stored in normal columns, while the document-like parts of a recipe are
stored in `jsonb`:

```sql
items
  name           text primary key
  default_unit   text
  default_amount double precision
  fresh          boolean

recipes
  name        text primary key
  ingredients jsonb   -- ordered array with embedded item snapshots
  prep        jsonb   -- string array
  process     jsonb   -- string array
  notes       jsonb   -- string array
```

This keeps the flexible recipe/ingredient shape without needing MongoDB, while still allowing
recipes and items to be looked up by name efficiently.

## Run with Docker Compose

```bash
cp .env.example .env
# edit .env and set real passwords
docker compose up --build
```

This starts:

- `backend` on <http://localhost:8081>
- `postgres` on `${POSTGRES_PORT:-5432}` with a persistent `postgres-data` volume

If a local PostgreSQL instance already uses port `5432`, set `POSTGRES_PORT=5433` in `.env`.

Database migrations are applied and seed data is inserted automatically on startup when the
tables are empty.

## Run locally

Requirements:

- .NET SDK 10
- PostgreSQL 16 or newer

Create a database and start the backend:

```bash
createdb dtra

export DTRA_USER_USERNAME=user
export DTRA_USER_PASSWORD=secret
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=dtra;Username=oschdi'

dotnet run --project src/DtraBackend
```

The default connection string in `appsettings.json` is for a local `dtra` database with user
`dtra`/password `dtra`. Override it with `ConnectionStrings__DefaultConnection` when needed.

Migrations can also be run manually:

```bash
dotnet tool restore
dotnet ef database update --project src/DtraBackend --startup-project src/DtraBackend
```

## API

| Method | Path | Auth | Description |
| --- | --- | --- | --- |
| `GET` | `/item/getAllItems` | – | All known items |
| `GET` | `/item/list` | – | Current shopping list |
| `PUT` | `/item/addItems` | – | Add quantities to the shopping list |
| `PUT` | `/item/removeItems` | – | Remove quantities from the shopping list |
| `POST` | `/item` | Basic, role `ADMIN` | Create or update an item |
| `DELETE` | `/item/{itemName}` | – | Delete an item |
| `GET` | `/recipe/getAllNames` | – | Recipe names |
| `GET` | `/recipe/{recipeName}` | – | Full recipe |
| `POST` | `/recipe` | Basic, role `ADMIN` | Create or update a recipe |
| `DELETE` | `/recipe/{recipeName}` | – | Delete a recipe |
| `POST` | `/login` | Basic | Validate credentials; returns `{ "authenticated": true, "name": ... }` |
| `POST` | `/logout` | – | No-op logout endpoint used by the frontend |

Example:

```bash
# public read
curl http://localhost:8081/recipe/getAllNames

# authenticated write
curl -u user:secret \
  -H 'Content-Type: application/json' \
  -d '{"name":"Salat","unitString":"","amount":1,"fresh":true}' \
  http://localhost:8081/item

# recipe input uses flat ingredients; the API returns embedded item snapshots
curl -u user:secret \
  -H 'Content-Type: application/json' \
  -d '{"name":"Reis","ingredients":[{"name":"Reis","amount":"250.0","unit":"g"}],"prep":["__Reis__ waschen"],"process":[],"notes":[]}' \
  http://localhost:8081/recipe
```

Amounts are accepted as JSON numbers or strings (`250` or `"250.0"`), matching the Angular
client and the original Jackson configuration.

## Tests

```bash
dotnet test
```

The tests cover recipe placeholder resolution, the in-memory shopping list, and recipe
construction with item snapshots.

## Configuration

| Setting | Environment variable | Default |
| --- | --- | --- |
| Database connection | `ConnectionStrings__DefaultConnection` | local `dtra` database |
| API username | `DTRA_USER_USERNAME` | required |
| API password | `DTRA_USER_PASSWORD` | required |
| CORS origins | `Cors__AllowedOrigins__0`, ... | localhost/docker frontend |
| Seed data | `SeedData__Enabled` | `true` |
| Listen URL | `ASPNETCORE_URLS` / `Urls` | `http://+:8081` |

`DTRA_USER_USERNAME` and `DTRA_USER_PASSWORD` are required; the application fails fast if they
are missing.
