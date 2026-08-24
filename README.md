# Product Search Microservice

A containerized product catalog microservice built via [GitHub Spec Kit](https://github.com/github/spec-kit)'s spec-driven workflow: React frontend, .NET 10 backend (DDD-layered), MongoDB, full CRUD + search.

## Stack

- **Frontend**: React 19 + TypeScript + Vite + TanStack Query
- **Backend**: .NET 10, layered as Domain / Application / Infrastructure / Api
- **Database**: MongoDB (native queries + text index for search — no external search engine)
- **Tests**: xUnit + FluentAssertions + Moq (unit), Testcontainers.MongoDb (integration), Vitest + React Testing Library (frontend)

## Project artifacts

- Constitution, spec, plan, tasks: [specs/001-product-search-service/](specs/001-product-search-service/)
- API contract: [specs/001-product-search-service/contracts/products-api.yaml](specs/001-product-search-service/contracts/products-api.yaml)
- Validation scenarios: [specs/001-product-search-service/quickstart.md](specs/001-product-search-service/quickstart.md)

## Claude Code artifacts

On branch `demo/claude-artifacts-showcase`: [claude-artifacts-showcase/README.md](claude-artifacts-showcase/README.md) tours every Claude Code artifact type present in this repo — sub-agents, skills, hooks, nested rules, and document templates.

## Running locally (native)

```powershell
docker run -d --name products-mongo -p 27017:27017 mongo:7

cd backend/src/ProductSearch.Api
dotnet run

cd frontend
npm install
npm run dev
```

## Running via Docker

```powershell
docker compose up --build
```

- Frontend: http://localhost:5173
- Backend API: http://localhost:8080 (Swagger at `/swagger`, health at `/health`)
- MongoDB: localhost:27017

## Running tests

```powershell
dotnet test backend/ProductSearch.slnx
cd frontend && npm test
```
