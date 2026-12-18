# AspNetCoreWebApi

ASP.NET Core Web API project demonstrating incremental CRUD development, input validation, thread-safe in-memory storage, and `ProblemDetails` error responses.

## Endpoints

### v1 (`api/items`)
- Basic CRUD operations in `Controllers/ItemsController.cs`.

### v2 (`api/v2/items`)
- `GET /api/v2/items` — List all items (`200 OK`)
- `GET /api/v2/items/{id}` — Get item by ID (`200 OK`, `400 Bad Request`, `404 Not Found`)
- `POST /api/v2/items` — Create item with validation (`201 Created`, `400 Bad Request`, `409 Conflict`)
- `PUT /api/v2/items/{id}` — Update item with ID check and validation (`204 No Content`, `400 Bad Request`, `404 Not Found`)
- `DELETE /api/v2/items/{id}` — Delete item (`204 No Content`, `400 Bad Request`, `404 Not Found`)

## Run Locally
```bash
dotnet restore
dotnet run