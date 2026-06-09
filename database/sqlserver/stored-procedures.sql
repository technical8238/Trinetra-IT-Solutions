USE TrinetraEnterpriseDb;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CreateLead
    @Name NVARCHAR(160),
    @Email NVARCHAR(256),
    @Phone NVARCHAR(40) = NULL,
    @Company NVARCHAR(160) = NULL,
    @Source NVARCHAR(80),
    @Message NVARCHAR(4000)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LeadId UNIQUEIDENTIFIER = NEWID();
    DECLARE @Score INT = 15;

    IF @Phone IS NOT NULL AND LEN(@Phone) > 0 SET @Score += 20;
    IF @Company IS NOT NULL AND LEN(@Company) > 0 SET @Score += 20;
    IF @Message LIKE '%enterprise%' OR @Message LIKE '%urgent%' OR @Message LIKE '%integration%' SET @Score += 25;
    IF @Source LIKE '%whitepaper%' OR @Source LIKE '%webinar%' SET @Score += 10;

    INSERT INTO dbo.Leads (Id, Name, Email, Phone, Company, Source, Message, Score, Temperature)
    VALUES (@LeadId, @Name, LOWER(@Email), @Phone, @Company, @Source, @Message, @Score,
        CASE WHEN @Score >= 75 THEN 2 WHEN @Score >= 40 THEN 1 ELSE 0 END);

    INSERT INTO dbo.LeadScores (LeadId, Activity, Points, Notes)
    VALUES (@LeadId, @Source, @Score, N'Created by usp_CreateLead');

    SELECT * FROM dbo.Leads WHERE Id = @LeadId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_RecordDownload
    @LeadId UNIQUEIDENTIFIER = NULL,
    @ResourceItemId UNIQUEIDENTIFIER = NULL,
    @WhitepaperId UNIQUEIDENTIFIER = NULL,
    @IpAddress NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Downloads (LeadId, ResourceItemId, WhitepaperId, IpAddress)
    VALUES (@LeadId, @ResourceItemId, @WhitepaperId, @IpAddress);

    IF @LeadId IS NOT NULL
    BEGIN
        INSERT INTO dbo.LeadScores (LeadId, Activity, Points, Notes)
        VALUES (@LeadId, N'download', 10, N'Resource or whitepaper download');

        UPDATE dbo.Leads
        SET Score = CASE WHEN Score + 10 > 100 THEN 100 ELSE Score + 10 END,
            Temperature = CASE WHEN Score + 10 >= 75 THEN 2 WHEN Score + 10 >= 40 THEN 1 ELSE 0 END,
            UpdatedAt = SYSDATETIMEOFFSET()
        WHERE Id = @LeadId;
    END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetAnalyticsOverview
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Leads = (SELECT COUNT(1) FROM dbo.Leads),
        HotLeads = (SELECT COUNT(1) FROM dbo.Leads WHERE Temperature = 2),
        Downloads = (SELECT COUNT(1) FROM dbo.Downloads),
        Appointments = (SELECT COUNT(1) FROM dbo.Appointments),
        EventRegistrations = (SELECT COUNT(1) FROM dbo.EventRegistrations),
        WebinarRegistrations = (SELECT COUNT(1) FROM dbo.WebinarRegistrations),
        NewsletterSubscribers = (SELECT COUNT(1) FROM dbo.NewsletterSubscribers);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_SearchKnowledgeBase
    @Query NVARCHAR(300),
    @Locale NVARCHAR(12) = N'en'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 10 SourceType, Title, Snippet
    FROM (
        SELECT N'Service' AS SourceType, Title, Summary AS Snippet FROM dbo.Services WHERE Title LIKE '%' + @Query + '%' OR Summary LIKE '%' + @Query + '%'
        UNION ALL
        SELECT N'FAQ', Question, Answer FROM dbo.Faqs WHERE Locale = @Locale AND (Question LIKE '%' + @Query + '%' OR Answer LIKE '%' + @Query + '%')
        UNION ALL
        SELECT N'Blog', Title, Excerpt FROM dbo.Blogs WHERE Title LIKE '%' + @Query + '%' OR Excerpt LIKE '%' + @Query + '%'
        UNION ALL
        SELECT N'Resource', Title, Type FROM dbo.Resources WHERE Title LIKE '%' + @Query + '%'
    ) kb;
END;
GO

