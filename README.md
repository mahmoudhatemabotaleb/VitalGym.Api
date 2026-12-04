# Vital Gym API

Backend for a gym management system, built with **ASP.NET Core 8 Web API**, **EF Core** and **SQL Server**.
It covers members, plans, subscriptions, payments, attendance (QR), classes and bookings, trainers, expenses, daily cash closing, reports, a dashboard, club settings and an audit log.

The business rules come from the Vital Gym PRD (v2.0). The API is backend only; there is no frontend in this repository.

## Tech stack

- ASP.NET Core 8 (Web API, controllers)
- Entity Framework Core 8 + SQL Server (LocalDB for development)
- ASP.NET Core Identity + JWT bearer authentication
- QRCoder (member QR images)
- Swagger / OpenAPI

## Solution structure

```
VitalGym.sln
├── VitalGym.Domain          Entities and enums
├── VitalGym.Application     DTOs, service interfaces, business exceptions
├── VitalGym.Infrastructure  DbContext, configurations, migrations, services, Identity
└── VitalGym.Api             Controllers, middleware, Program.cs
```

Dependencies flow inward: Api -> Infrastructure -> Application -> Domain.

## Features

- **Members**: create, update, search with paging, activate/deactivate (blocked while the member has an open visit), unique member code (`VG` + date + random part), activity timeline.
- **Plans**: create, update, activate/deactivate; seeded with monthly (30), quarterly (90) and yearly (365) plans at price 0.
- **Subscriptions**: renewal starts the day after the current end date, end date = start + (duration - 1), price at purchase is kept, cancel, printable receipt data. A paid subscription and its payment are saved in one transaction, with an optional `Idempotency-Key` header to prevent duplicate payments.
- **Payments**: list with member and date filters.
- **Attendance**: check-in/out, QR scan check-in/out, one open visit per member (enforced by a filtered unique index), CSV export of all matching rows.
- **Member card**: card data and QR PNG (the QR carries only the member id and code; the server checks eligibility on every scan).
- **Trainers, classes, bookings**: capacity checks with locking, duplicate booking prevention, re-activating a cancelled booking reuses the same row, attendance confirmation.
- **Expenses**, **daily cash closing** (one immutable snapshot per day), **financial report**, **dashboard**.
- **Club settings** and a renewal message template (`{name}`, `{gym}`, `{plan}`, `{date}`) with a ready WhatsApp link. The system never sends messages by itself.
- **Audit log** of API calls (user, method, path, status, duration, IP). Request bodies are never stored, and sensitive query values are masked.
- **Users and roles**: Admin, Reception, Accountant.

## Roles

| Area | Admin | Reception | Accountant |
|---|:-:|:-:|:-:|
| View members, plans, subscriptions | yes | yes | yes |
| Create/update members, sell subscriptions | yes | yes | no |
| Activate/deactivate members, cancel subscriptions | yes | no | no |
| Manage plans, trainers, users, settings | yes | no | no |
| Attendance, QR, member cards, classes, bookings | yes | yes | no |
| Payments, expenses, cash closing, reports | yes | no | yes |
| Dashboard | yes | yes (without money figures) | yes |
| Audit log | yes | no | no |

## Endpoints

| Area | Endpoints |
|---|---|
| Auth | `POST /api/auth/login`, `GET /api/auth/me` |
| Users | `GET/POST /api/users`, `POST /api/users/{id}/activate`, `POST /api/users/{id}/deactivate` |
| Members | `GET/POST /api/members`, `GET/PUT /api/members/{id}`, `POST /api/members/{id}/activate`, `POST /api/members/{id}/deactivate`, `GET /api/members/{id}/activity`, `GET /api/members/{id}/card`, `GET /api/members/{id}/qr` |
| Plans | `GET/POST /api/plans`, `GET/PUT /api/plans/{id}`, `POST /api/plans/{id}/activate`, `POST /api/plans/{id}/deactivate` |
| Subscriptions | `GET/POST /api/subscriptions`, `GET /api/subscriptions/{id}`, `POST /api/subscriptions/{id}/cancel`, `GET /api/subscriptions/{id}/receipt`, `GET /api/subscriptions/{id}/renewal-message` |
| Payments | `GET /api/payments` |
| Attendance | `GET /api/attendance`, `POST /api/attendance/check-in`, `POST /api/attendance/check-out`, `POST /api/attendance/scan/check-in`, `POST /api/attendance/scan/check-out`, `GET /api/attendance/export` |
| Trainers | `GET/POST /api/trainers`, `GET/PUT /api/trainers/{id}`, `POST /api/trainers/{id}/activate`, `POST /api/trainers/{id}/deactivate` |
| Classes | `GET/POST /api/classes`, `GET/PUT /api/classes/{id}`, `POST /api/classes/{id}/cancel` |
| Bookings | `GET/POST /api/classes/{classId}/bookings`, `POST /api/bookings/{id}/cancel`, `POST /api/bookings/{id}/attend` |
| Expenses | `GET/POST /api/expenses`, `GET/PUT /api/expenses/{id}` |
| Cash closing | `GET /api/cash-closing/summary`, `POST /api/cash-closing`, `GET /api/cash-closing` |
| Reports | `GET /api/reports/financial` |
| Dashboard | `GET /api/dashboard` |
| Settings | `GET/PUT /api/gym-settings` |
| Audit | `GET /api/audit-logs` |

Business errors return JSON like `{ "code": "ALREADY_CHECKED_IN", "message": "..." }` with a stable `code`.

## Getting started (Visual Studio 2022)

1. Install the **.NET 8 SDK** and the *ASP.NET and web development* workload (it includes SQL Server LocalDB).
2. Open `VitalGym.sln`.
3. Set secrets for local development: right-click `VitalGym.Api` -> **Manage User Secrets** and add:

   ```json
   {
     "Jwt": { "Key": "a-long-random-key-of-at-least-32-characters" },
     "SeedAdmin": { "Email": "admin@example.com", "Password": "A-strong-password-1!" }
   }
   ```

4. Check the connection string in `VitalGym.Api/appsettings.json` (LocalDB by default).
5. Open **Tools -> NuGet Package Manager -> Package Manager Console**, set *Default project* to `VitalGym.Infrastructure`, and run `Update-Database`.
6. Set `VitalGym.Api` as the startup project and press **F5**. Swagger opens in the browser.
7. Call `POST /api/auth/login` with the seeded admin, copy the token, press **Authorize** in Swagger and paste it (without the word `Bearer`).

On startup the app creates the three roles and the first admin from `SeedAdmin` if they do not exist.

## Configuration

| Key | Meaning |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `Jwt:Key` / `Jwt:Issuer` / `Jwt:Audience` / `Jwt:ExpiryMinutes` | Token signing and lifetime (key must be at least 32 characters) |
| `SeedAdmin:Email` / `SeedAdmin:Password` | First admin account |

Never commit real secrets. Use User Secrets in development and environment variables or a secret store in production.

## Design notes

- Money uses `decimal(18,2)`; payment, expense and closing amounts are validated to two decimals.
- Timestamps are stored in UTC; day boundaries and reports use the Africa/Cairo time zone.
- Financial history is never deleted: use cancel or deactivate instead of delete.
- Open items from the PRD that are intentionally not implemented: refunds, subscription freeze, discount policy, multi-branch support, automatic messaging, and an official receipt number.
