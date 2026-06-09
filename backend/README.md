# Backend

The backend follows Clean Architecture:

- `Trinetra.Domain`: entities and enums
- `Trinetra.Application`: CQRS, DTOs, validation, service contracts
- `Trinetra.Persistence`: EF Core SQL Server context and repositories
- `Trinetra.Infrastructure`: JWT, AI, CRM, email, meeting integrations
- `Trinetra.Api`: controllers, authentication, rate limiting, OpenAPI

Run:

```powershell
dotnet restore src/Trinetra.Api/Trinetra.Api.csproj
dotnet run --project src/Trinetra.Api/Trinetra.Api.csproj
```

