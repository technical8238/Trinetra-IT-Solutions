# TRINETRA IT SOLUTIONS Enterprise Digital Platform

Company: TRINETRA IT SOLUTIONS  
Tagline: Transforming Ideas into Digital Success  
Phone: +91 8849701206  
Email: technical8238@gmail.com  
Location: Vadodara, Gujarat, India

This repository is a production-style enterprise scaffold for a corporate website, CMS, CRM-ready lead engine, client portal, booking system, AI chat assistant, analytics dashboard, and SQL Server backed API.

## Technology Stack

- Frontend: Angular 20, Angular Signals, Angular Material, PrimeNG, Tailwind CSS, SCSS, SSR, PWA
- Backend: ASP.NET Core .NET 10, Clean Architecture, CQRS, MediatR, JWT, Repository Pattern, AutoMapper, FluentValidation, Serilog
- Database: SQL Server, Entity Framework Core, migrations, stored procedures
- Deployment: Docker, IIS, Azure App Service, GitHub Actions

## Repository Layout

```text
frontend/                     Angular public site, admin UI, client portal
backend/                      ASP.NET Core Clean Architecture API
database/sqlserver/           SQL Server schema, seed data, stored procedures
docs/                         Architecture, ERD, API endpoints, deployment guide
.github/workflows/            CI/CD pipeline
docker-compose.yml            Local container orchestration
```

## Main Modules

- Public website: home, about, services, industries, technologies, portfolio, case studies, blog, careers, contact, consultation, testimonials, resources, whitepapers, events, webinars, portal login
- Admin CMS: pages, blogs, services, portfolio, case studies, testimonials, FAQs, resources, events, webinars, homepage sections
- Lead engine: lead capture, scoring, visitor events, downloads, webinar registrations, hot/warm/cold classification
- Integrations: OpenAI, Google/Outlook calendar, Zoom, Google Meet, HubSpot, Zoho, Salesforce, WhatsApp, Mailchimp, SendGrid
- Client portal: projects, documents, invoices, support tickets, project dashboard
- Analytics: visitors, leads, conversion, downloads, events, webinars, traffic sources, devices, geography

## Quick Start

Prerequisites:

- .NET 10 SDK
- Node.js 22 LTS or newer
- SQL Server 2022 or newer
- Docker Desktop

Run with Docker:

```powershell
docker compose up --build
```

Backend:

```powershell
cd backend
dotnet restore
dotnet ef database update --project src/Trinetra.Persistence --startup-project src/Trinetra.Api
dotnet run --project src/Trinetra.Api
```

Frontend:

```powershell
cd frontend
npm install
npm run dev:ssr
```

## Important Configuration

Copy each sample file and configure secrets locally or in Azure Key Vault:

- `backend/src/Trinetra.Api/appsettings.Production.json`
- `frontend/src/environments/environment.prod.ts`
- GitHub repository secrets listed in `.github/workflows/ci-cd.yml`

Never commit production secrets. Use Azure Key Vault, GitHub Actions secrets, or IIS environment variables.

## Verification Notes

The generated source is ready for dependency installation and build validation in an environment with .NET 10 and Node available. This Codex session did not have the required SDKs available on PATH, so live compilation was not performed here.

