# Architecture

## Overview

The platform uses a modular Clean Architecture backend and a route-driven Angular frontend. The API is designed around CQRS with MediatR so read models, write actions, validation, auditing, and integration side effects remain explicit.

```mermaid
flowchart LR
  Visitor["Website Visitor"] --> Angular["Angular SSR + PWA"]
  Client["Client User"] --> Portal["Client Portal"]
  Admin["Admin User"] --> AdminUi["Admin CMS"]
  Angular --> Api["ASP.NET Core API"]
  Portal --> Api
  AdminUi --> Api
  Api --> App["Application CQRS"]
  App --> Domain["Domain Entities"]
  App --> Repos["Repository Contracts"]
  Repos --> Ef["EF Core Persistence"]
  Ef --> Sql["SQL Server"]
  App --> Integrations["Integration Contracts"]
  Integrations --> OpenAI["OpenAI"]
  Integrations --> Crm["HubSpot / Zoho / Salesforce"]
  Integrations --> Calendar["Google / Outlook Calendar"]
  Integrations --> Meeting["Zoom / Google Meet"]
  Integrations --> Email["SendGrid / Mailchimp"]
  Integrations --> WhatsApp["WhatsApp API"]
```

## Key Runtime Flows

### Lead Capture

1. Visitor submits contact, consultation, download, event, or webinar form.
2. API validates with FluentValidation.
3. Lead is saved and scored.
4. Visitor event is stored for analytics.
5. CRM sync job sends the lead to the configured provider.
6. Email or WhatsApp notification is sent to the business.

### AI Chat

1. Visitor asks a question in the chat widget.
2. API stores the conversation message.
3. Knowledge base snippets are searched from FAQs, services, pages, resources, and case studies.
4. OpenAI service creates a grounded response.
5. Lead qualification fields are updated when the user shares contact data or intent.

### Appointment Booking

1. Visitor selects service, date, and time slot.
2. API checks availability and creates an appointment.
3. Calendar integration creates the event.
4. Meeting provider creates Zoom or Google Meet link.
5. Confirmation and reminders are queued.

## Security

- JWT access tokens and refresh tokens
- Role based access control
- Permission claims for admin operations
- API rate limiting
- CSRF protection for browser-originated state changes
- XSS-safe Angular templates and sanitization
- SQL injection protection through EF Core parameters and stored procedure parameters
- Audit log for authentication, CMS, lead, billing, and admin actions

## SEO And Performance

- Angular SSR for crawlable public pages
- Localized SEO routes: `/en`, `/gu`, `/hi`
- Schema.org organization, service, article, event, breadcrumb data
- Open Graph and canonical tags
- Sitemap and robots.txt generation
- PWA app shell and cache strategy
- Lighthouse target: 90+

