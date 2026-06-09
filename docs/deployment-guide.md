# Deployment Guide

## Environments

- Local: Docker Compose with SQL Server, API, and Angular SSR server
- Staging: Azure App Service or container app with staging SQL database
- Production: Azure App Service, Azure SQL, Azure Key Vault, Application Insights
- IIS: Windows Server hosting for the API and Angular SSR bundle

## Required Secrets

Configure these in GitHub Actions, Azure Key Vault, or IIS environment variables:

```text
ConnectionStrings__DefaultConnection
Jwt__Issuer
Jwt__Audience
Jwt__SigningKey
OpenAI__ApiKey
SendGrid__ApiKey
Mailchimp__ApiKey
WhatsApp__AccessToken
HubSpot__ApiKey
Zoho__ClientId
Zoho__ClientSecret
Salesforce__ClientId
Salesforce__ClientSecret
GoogleCalendar__ClientId
GoogleCalendar__ClientSecret
OutlookCalendar__ClientId
OutlookCalendar__ClientSecret
Zoom__ClientId
Zoom__ClientSecret
```

## Docker

```powershell
docker compose up --build
```

Services:

- SQL Server: `localhost,1433`
- API: `http://localhost:8080`
- Frontend SSR: `http://localhost:4200`

## Azure App Service

1. Create Azure SQL Database.
2. Create API App Service or container app.
3. Create frontend App Service or container app.
4. Add secrets to Azure Key Vault.
5. Enable managed identity for App Services.
6. Configure Application Insights.
7. Run EF Core migrations during release.
8. Point DNS to Azure Front Door or App Service custom domain.
9. Enable HTTPS-only and HSTS.

## IIS

1. Install .NET 10 Hosting Bundle.
2. Publish API:

```powershell
dotnet publish backend/src/Trinetra.Api -c Release -o C:\inetpub\trinetra-api
```

3. Publish frontend SSR bundle:

```powershell
cd frontend
npm install
npm run build:ssr
```

4. Configure IIS sites with environment variables and HTTPS bindings.
5. Use URL Rewrite for canonical host and HTTPS redirect.

## Release Checklist

- Run API tests.
- Run frontend tests and production build.
- Run EF Core migrations against staging.
- Verify sitemap, robots.txt, Open Graph, and canonical URLs.
- Verify JWT auth, RBAC, rate limiting, and refresh tokens.
- Verify contact form, lead scoring, CRM sync, email notification, and booking.
- Run Lighthouse on key public pages.
