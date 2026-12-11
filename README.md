# GameNewsApi

A RESTful Web API built with **ASP.NET Core** and **PostgreSQL** for managing and serving gaming news. Designed with a clean 3-tier architecture, input validation, and built-in API protection.

## Tech Stack
* **Framework:** ASP.NET Core (.NET 10)
* **Database:** PostgreSQL + Entity Framework Core (Npgsql)
* **Documentation:** OpenAPI + Scalar UI

## Key Features
* **Architecture:** Thin controllers (`Controller -> Service -> DbContext`) using DTOs and `[Url]` / `[Required]` validation.
* **Header Authentication:** Write operations (`POST`, `PUT`, `DELETE`) require a valid `X-Api-Key` HTTP header.
* **Filtering & Pagination:** Public `GET` endpoint supports case-insensitive `category` filtering and pagination (`page`, `pageSize` capped at a maximum of `20` items).
* **Protection & Error Handling:** Fixed-window Rate Limiting (`429 Too Many Requests`) on public reads and standardized `ProblemDetails` JSON error responses.
* **Interactive Docs:** Built-in Scalar UI available at `/scalar/v1` in development mode.

## API Endpoints

| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/news` | Public (Rate Limited) | Get paginated news (`?category=...&page=1&pageSize=3`) |
| `POST` | `/api/news` | `X-Api-Key` Header | Create a new article |
| `PUT` | `/api/news/{id}` | `X-Api-Key` Header | Update an existing article (ignores empty fields) |
| `DELETE` | `/api/news/{id}` | `X-Api-Key` Header | Delete an article by ID |

## Getting Started
1. Clone the repository and configure your PostgreSQL connection string and `ApiKey` via `dotnet user-secrets` (or `appsettings.json`).
2. Apply database migrations to create the schema:
   ```bash
   dotnet ef database update
3. Run the project and open `/scalar/v1` in your browser to test the endpoints.
