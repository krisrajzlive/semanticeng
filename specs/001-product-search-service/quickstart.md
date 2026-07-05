# Quickstart: Product Search Microservice

Validation guide for confirming the feature works end-to-end once
implemented (used in Phase 7 - Run Locally). See
[contracts/products-api.yaml](./contracts/products-api.yaml) for full request/
response schemas and [data-model.md](./data-model.md) for field definitions.

## Prerequisites

- Docker Desktop running (for MongoDB; backend/frontend containers optional
  at this stage — can also run natively for faster local iteration).
- .NET 10 SDK installed (backend).
- Node.js 24+ installed (frontend).

## Setup

```powershell
# Start MongoDB only, for native backend/frontend dev
docker run -d --name products-mongo -p 27017:27017 mongo:7

# Backend
cd backend/src/ProductSearch.Api
dotnet run

# Frontend (separate terminal)
cd frontend
npm install
npm run dev
```

## Validation scenarios

Each scenario maps directly to an acceptance scenario in
[spec.md](./spec.md).

1. **Create a product** (User Story 2, AS1)
   ```powershell
   curl -X POST http://localhost:5000/api/products -H "Content-Type: application/json" -d '{"name":"Wireless Mouse","description":"Ergonomic wireless mouse","category":"Electronics","price":19.99,"sku":"WM-001","stockQuantity":100,"tags":["wireless","mouse","electronics"]}'
   ```
   Expected: `201 Created`, response body contains generated `id`,
   `createdAt`, `updatedAt`.

2. **Reject duplicate SKU** (User Story 2, AS2)
   Repeat the same request. Expected: `409 Conflict`.

3. **Search by keyword** (User Story 1, AS1)
   ```powershell
   curl "http://localhost:5000/api/products?q=wireless"
   ```
   Expected: `200 OK`, `items` includes the product created above.

4. **Filter by category and price range** (User Story 1, AS2)
   ```powershell
   curl "http://localhost:5000/api/products?category=Electronics&minPrice=10&maxPrice=25"
   ```
   Expected: `200 OK`, product appears; changing `maxPrice` to `5` returns an
   empty `items` array with `totalCount: 0`, not an error (User Story 1 AS4).

5. **Update a product** (User Story 3, AS1)
   ```powershell
   curl -X PUT http://localhost:5000/api/products/{id} -H "Content-Type: application/json" -d '{"price": 17.99}'
   ```
   Expected: `200 OK`, `price` updated, `updatedAt` changed.

6. **Reject invalid update** (User Story 3, AS2)
   ```powershell
   curl -X PUT http://localhost:5000/api/products/{id} -H "Content-Type: application/json" -d '{"price": -5}'
   ```
   Expected: `400 Bad Request` with a `ValidationError` body naming the
   `price` field; original value unchanged.

7. **Delete a product** (User Story 4, AS1)
   ```powershell
   curl -X DELETE http://localhost:5000/api/products/{id}
   ```
   Expected: `204 No Content`; subsequent GET on the same id returns `404`.

8. **Health check** (constitution Principle VII)
   ```powershell
   curl http://localhost:5000/health
   ```
   Expected: `200 OK` while MongoDB is reachable.

## Automated equivalent

All scenarios above are also encoded as integration tests in
`backend/tests/ProductSearch.IntegrationTests` (Phase 6), runnable via:

```powershell
dotnet test backend/tests/ProductSearch.IntegrationTests
```
