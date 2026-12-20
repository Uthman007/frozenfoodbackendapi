# Sabel Frozen Foods API

ASP.NET Core 10 Web API for the Sabel Frozen Foods React storefront. It uses EF Core with PostgreSQL and ASP.NET Core Identity API bearer tokens for customer accounts.
This repository contains the backend API for the frozen food business.

## Run locally

```powershell
dotnet restore
dotnet run
```

The API listens on the URL printed by `dotnet run`. In development, the OpenAPI document is at `/openapi/v1.json`. The PostgreSQL database and schema must be available before launch. The API creates its schema and seeds the catalog automatically on first launch.

Configure the PostgreSQL connection string with the `ConnectionStrings__Sabel` environment variable, for example:

```powershell
$env:ConnectionStrings__Sabel = "Host=localhost;Port=5432;Database=sabel_frozen_foods;Username=postgres;Password=your-password"
```

## Configure an administrator

Set bootstrap credentials before the first run. Do not commit real credentials.

```powershell
$env:BootstrapAdmin__Email = "admin@example.com"
$env:BootstrapAdmin__Password = "Use-A-Unique-Strong-Password1"
dotnet run
```

The configured user is assigned the `Admin` role, which is required to update catalog prices. Customer registration does not grant elevated roles.

## Endpoints

| Method | Route | Access | Purpose |
| --- | --- | --- | --- |
| GET | `/api/health` | Public | Health check |
| GET | `/api/catalog/groups` | Public | Catalog groups in display order |
| GET | `/api/catalog/products` | Public | Active products; optional `search` and `groupId` filters |
| PUT | `/api/catalog/products/{id}/price` | Admin | Update a product price with `{ "price": 3500 }` |
| POST | `/api/auth/register` | Public | Identity account registration |
| POST | `/api/auth/login` | Public | Identity login; request `useCookies: false` for bearer tokens |
| GET | `/api/auth/me` | Authenticated | Current account summary |

Identity API endpoints also provide refresh and account management routes under `/api/auth`. Send the access token as `Authorization: Bearer <token>`.

## Frontend setup

The Vite app runs on `http://localhost:5173`, which is allowed by the development CORS policy. Configure `Frontend:Origins` for the exact deployed frontend origins in production. Store bootstrap admin credentials in a secret manager or environment variables.

The product response includes `imageUrl`, `group`, `groupId`, `price`, and `unit`; the existing frontend can map those fields to its product cards. Prices are in Nigerian naira per kilogram.
