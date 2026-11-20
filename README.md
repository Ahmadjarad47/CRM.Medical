# CRM.Medical

Backend for a production **medical laboratory platform and CRM** ([syrian-medical.tech](https://syrian-medical.tech)), built with **.NET 10**, Clean Architecture and CQRS.

It covers the day-to-day workflows of a lab and its partners: patients, doctors, lab partners, test requests and results, appointments, insurance approvals, accounting, an online store, content management, and real-time chat.

## ✨ Features

| Area | What it does |
|---|---|
| **Medical workflow** | Medical tests and categories, test requests, test results, appointments, doctor availability, external patients, doctor reports |
| **Insurance** | Insurance companies and approval requests |
| **Accounting** | Lab account payments and statement files |
| **Store** | Products and categories, cart, coupons, orders, payment transactions, store banners and sliders |
| **Portal & content** | Pages with translations and versions, banners, ads, slide cards, welcome pages, subscription packages |
| **Service requests** | Client join requests, contract service requests, vacant jobs and employment applications |
| **Chat & presence** | Real-time conversations, read receipts, attachments, and online-user presence over SignalR |
| **Notifications** | In-app notifications and push notifications (Firebase), email |
| **Auth & access** | JWT + refresh tokens, ASP.NET Identity, role management, access policies, special accounts |
| **Operations** | Health endpoints, dashboards, complaints and support, database seeding |

## 🏗 Architecture

Clean Architecture with CQRS (MediatR) and a pipeline of cross-cutting behaviors.

```
CRM.Medical.API             Controllers (Admin / Doctor / Lab partner / Patient / User / System), filters, middleware, exception handlers
CRM.Medical.Application     Features (commands & queries), MediatR behaviors, validation, authorization, contracts
CRM.Medical.Domain          Entities and domain enums
CRM.Medical.Infrastructure  EF Core + PostgreSQL, migrations, Redis caching, object storage, email, auth, seeding
CRM.Medical.RealTime        SignalR hubs (chat, online users), Redis-backed presence
CRM.Medical.Tests           xUnit tests
```

## 🧰 Tech Stack

- **.NET 10**, ASP.NET Core Web API, Swagger / OpenAPI
- **MediatR**, **FluentValidation**, **Mapster**
- **Entity Framework Core** + **PostgreSQL** (Npgsql), ASP.NET Core Identity
- **Redis** (distributed cache and presence tracking)
- **SignalR** for real-time features. Contracts are documented in [`docs/realtime`](docs/realtime) (AsyncAPI + hub guides)
- **JWT Bearer** authentication
- **Firebase Admin** (push notifications), **S3-compatible** object storage
- **xUnit** tests

## 🚀 Getting Started

**Prerequisites:** .NET 10 SDK, PostgreSQL, Redis.

```bash
git clone https://github.com/Ahmadjarad47/CRM.Medical.git
cd CRM.Medical

# configure connection strings and secrets (do not commit them)
#   CRM.Medical.API/appsettings.Development.json  or  environment variables

dotnet restore
dotnet ef database update --project CRM.Medical.Infrastructure --startup-project CRM.Medical.API
dotnet run --project CRM.Medical.API
```

Swagger UI is available in development once the API is running. Run the tests with:

```bash
dotnet test
```

## 🔄 CI/CD

GitHub Actions ([`.github/workflows`](.github/workflows)) restores, builds, tests and publishes the API on every push to `master`.

## 👤 Author

**Ahmad Jarad** — Full-Stack Developer · [GitHub](https://github.com/Ahmadjarad47)
