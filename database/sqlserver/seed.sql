USE TrinetraEnterpriseDb;
GO

INSERT INTO dbo.Roles (Name, Description)
SELECT v.Name, v.Description
FROM (VALUES
    (N'Admin', N'Full platform administration'),
    (N'Editor', N'CMS and content management'),
    (N'Sales', N'Leads, CRM, appointments, and analytics'),
    (N'Client', N'Client portal access')
) v(Name, Description)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Roles r WHERE r.Name = v.Name);
GO

INSERT INTO dbo.Permissions (Code, Description)
SELECT v.Code, v.Description
FROM (VALUES
    (N'cms.manage', N'Manage CMS content'),
    (N'leads.manage', N'Manage leads and scoring'),
    (N'analytics.view', N'View analytics dashboards'),
    (N'portal.manage', N'Manage client portal'),
    (N'integrations.manage', N'Manage integrations')
) v(Code, Description)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Permissions p WHERE p.Code = v.Code);
GO

INSERT INTO dbo.Services (Title, Slug, Summary, Content, Icon, SortOrder)
SELECT v.Title, v.Slug, v.Summary, v.Content, v.Icon, v.SortOrder
FROM (VALUES
    (N'Custom Software Development', N'custom-software-development', N'Business applications tailored to your operations.', N'Enterprise software discovery, design, delivery, and support.', N'CS', 1),
    (N'Web Development', N'web-development', N'Fast, SEO-ready corporate and transactional websites.', N'Angular SSR, PWA, CMS, analytics, and integrations.', N'WD', 2),
    (N'Enterprise Application Development', N'enterprise-application-development', N'Scalable systems for complex teams and workflows.', N'Clean architecture, secure APIs, and enterprise integrations.', N'EA', 3),
    (N'Angular Development', N'angular-development', N'Modern Angular applications with signals, SSR, and Material UI.', N'Angular 20, PrimeNG, Tailwind, PWA, and performance optimization.', N'NG', 4),
    (N'.NET Development', N'dotnet-development', N'Robust APIs and backend services on ASP.NET Core.', N'.NET 10, CQRS, MediatR, EF Core, JWT, and Serilog.', N'DN', 5),
    (N'AI Solutions', N'ai-solutions', N'AI assistants, knowledge search, and automated lead intelligence.', N'OpenAI integration, training panels, and qualification workflows.', N'AI', 6)
) v(Title, Slug, Summary, Content, Icon, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Services s WHERE s.Slug = v.Slug);
GO

INSERT INTO dbo.Faqs (Question, Answer, Locale)
SELECT v.Question, v.Answer, v.Locale
FROM (VALUES
    (N'Which services does TRINETRA IT SOLUTIONS provide?', N'We provide custom software, Angular, .NET, cloud, AI, e-commerce, API development, UI/UX, and maintenance.', N'en'),
    (N'Where is TRINETRA IT SOLUTIONS located?', N'We are located in Vadodara, Gujarat, India.', N'en'),
    (N'How can I request a consultation?', N'Use the consultation form, WhatsApp, phone, or email technical8238@gmail.com.', N'en')
) v(Question, Answer, Locale)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Faqs f WHERE f.Question = v.Question AND f.Locale = v.Locale);
GO

