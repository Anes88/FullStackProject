# Angular + .NET KPI Dashboard — progetto di prova

Progetto portfolio ispirato all'esperienza portali interni/report/KPI:
- **Frontend:** Angular (standalone components, HttpClient, RxJS)
- **Backend:** ASP.NET Core 8 Web API (minimal API)
- **Database:** SQLite locale con seed automatico (default, zero configurazione)
- **Database online gratuito (opzionale):** PostgreSQL su Neon o Supabase (piani free)

## Struttura
```
backend/KpiDashboard.Api/   API .NET 8 + EF Core + seed
frontend/                   App Angular dashboard KPI
```

## Avvio backend
Prerequisito: .NET 8 SDK (https://dotnet.microsoft.com/download)
```bash
cd backend/KpiDashboard.Api
dotnet restore
dotnet run
```
API su http://localhost:5000 — Swagger: http://localhost:5000/swagger
Al primo avvio crea `kpi.db` (SQLite) e inserisce dati seed (vendite mensili per regione/prodotto).

Endpoint:
- `GET /api/kpi/summary` — totale vendite, ordini, ticket medio, variazione %
- `GET /api/kpi/monthly` — vendite per mese
- `GET /api/kpi/by-region` — vendite per regione
- `GET /api/sales` — elenco vendite (filtri: `?region=`, `?month=`)

## Avvio frontend
Prerequisito: Node 18+
```bash
cd frontend
npm install
npm start
```
App su http://localhost:4200 (chiama API su localhost:5000, vedi `src/environments/environment.ts`).

## Usare un database online gratuito
Opzione consigliata: **Neon** (https://neon.tech) o **Supabase** (https://supabase.com), entrambi PostgreSQL free.
1. Crea progetto gratuito e copia la connection string.
2. In `backend/KpiDashboard.Api`: `dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL`
3. In `Program.cs` sostituisci `UseSqlite(...)` con `UseNpgsql(builder.Configuration.GetConnectionString("Default"))`.
4. Imposta la connection string senza committarla:
```bash
dotnet user-secrets set "ConnectionStrings:Default" "Host=...;Database=...;Username=...;Password=...;SSL Mode=Require"
```
Il seed in `Data/SeedData.cs` popola il DB al primo avvio anche su Postgres.

Alternative dati gratuiti senza DB: JSONPlaceholder (https://jsonplaceholder.typicode.com) per prototipi rapidi.

## Idee per estenderlo (portfolio)
- Grafici Chart.js per monthly/by-region
- Filtri regione/mese con reactive forms
- Autenticazione JWT (ruoli admin/viewer)
- Export report CSV/PDF
- Deploy: frontend Vercel/Netlify, API Render/Azure free tier, DB Neon
