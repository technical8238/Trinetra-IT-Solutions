# API Endpoints

Base URL: `/api/v1`

## Auth

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/auth/login` | Sign in and issue JWT plus refresh token |
| POST | `/auth/refresh` | Renew access token |
| POST | `/auth/logout` | Revoke refresh token |
| GET | `/auth/me` | Current user profile and permissions |

## Public Content

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/content/navigation` | Public navigation |
| GET | `/content/home` | Homepage sections |
| GET | `/content/pages/{slug}` | CMS page by slug |
| GET | `/services` | Service listing |
| GET | `/services/{slug}` | Service detail |
| GET | `/industries` | Industry listing |
| GET | `/technologies` | Technology listing |
| GET | `/portfolio` | Portfolio listing |
| GET | `/case-studies` | Case studies |
| GET | `/blogs` | Blog listing |
| GET | `/blogs/{slug}` | Blog detail |
| GET | `/resources` | Resource listing |
| GET | `/whitepapers` | Whitepaper listing |
| GET | `/events` | Event listing |
| GET | `/webinars` | Webinar listing |
| GET | `/testimonials` | Testimonials |

## Leads And Forms

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/leads/contact` | Contact form submission |
| POST | `/leads/consultation` | Request consultation |
| POST | `/leads/download` | Lead capture before resource download |
| POST | `/leads/newsletter` | Newsletter subscription |
| GET | `/admin/leads` | Admin lead list |
| GET | `/admin/leads/{id}` | Lead detail with score timeline |
| PATCH | `/admin/leads/{id}/status` | Update lead status |

## Booking

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/appointments/availability` | Available booking slots |
| POST | `/appointments` | Create appointment |
| GET | `/admin/appointments` | Admin appointment list |
| PATCH | `/admin/appointments/{id}/status` | Confirm, cancel, or reschedule |

## Chat

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/chat/sessions` | Start chat session |
| POST | `/chat/sessions/{id}/messages` | Send message and get AI response |
| GET | `/admin/chat/sessions` | Chat history |
| POST | `/admin/chat/knowledge` | Add training content |

## CMS Admin

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/admin/pages` | Create page |
| PUT | `/admin/pages/{id}` | Update page |
| POST | `/admin/blogs` | Create blog |
| PUT | `/admin/blogs/{id}` | Update blog |
| POST | `/admin/services` | Create service |
| PUT | `/admin/services/{id}` | Update service |
| POST | `/admin/resources` | Create resource |
| PUT | `/admin/resources/{id}` | Update resource |

## Client Portal

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/portal/projects` | Client projects |
| GET | `/portal/projects/{id}` | Project dashboard |
| GET | `/portal/invoices` | Invoice downloads |
| GET | `/portal/documents` | Shared documents |
| GET | `/portal/tickets` | Support tickets |
| POST | `/portal/tickets` | Create support ticket |

## Analytics

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/admin/analytics/overview` | Visitors, leads, conversion rate |
| GET | `/admin/analytics/traffic` | Sources, devices, geography |
| GET | `/admin/analytics/downloads` | Resource download analytics |
| GET | `/admin/analytics/events` | Event and webinar analytics |

