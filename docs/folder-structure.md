# Folder Structure

```text
trinetra-enterprise-platform/
  frontend/
    src/app/core/              Shell services, guards, interceptors, API clients
    src/app/features/public/   Corporate website pages
    src/app/features/admin/    CMS, analytics, leads, integrations
    src/app/features/portal/   Client portal
    src/app/shared/            UI components and pipes
    src/assets/                Images, icons, manifests
  backend/
    src/Trinetra.Api/          Controllers, auth, OpenAPI, middleware
    src/Trinetra.Application/  CQRS handlers, DTOs, validation, interfaces
    src/Trinetra.Domain/       Entities, enums, domain events
    src/Trinetra.Infrastructure/Integrations, email, JWT, OpenAI, CRM
    src/Trinetra.Persistence/  EF Core DbContext, repositories, migrations
    tests/                     Unit and integration tests
  database/sqlserver/          SQL schema, stored procedures, seed data
  docs/                        Architecture and deployment documentation
```

## Backend Layering

- Domain has no dependency on other projects.
- Application depends on Domain only.
- Persistence implements Application repository contracts using EF Core.
- Infrastructure implements external services: JWT, email, AI, CRM, calendar, meetings.
- API composes all layers and exposes versioned endpoints.

## Frontend Layering

- Core holds app shell services used globally.
- Shared holds dumb, reusable UI components.
- Feature folders own routes, page components, resolvers, and local state.
- Signals are used for page state, selected locale, lead forms, chat state, and admin dashboards.

