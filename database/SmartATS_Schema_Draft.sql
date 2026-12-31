/*
================================================================================
  SmartATS — SQL Server Schema Draft (Phase 1 Design Artifact)
  NOTE: Do NOT execute in Phase 1 unless previewing the schema.
        In Phase 2, Entity Framework Core Migrations + ASP.NET Core Identity
        will manage database creation and versioning (AspNetUsers, AspNetRoles).
================================================================================
*/

-- CREATE DATABASE SmartATS_Db;
-- GO
-- USE SmartATS_Db;
-- GO

-- 1. Candidate Profiles (1:1 with AspNetUsers from Identity in Phase 2)
CREATE TABLE dbo.CandidateProfiles
(
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId          NVARCHAR(450)     NOT NULL, -- FK -> AspNetUsers(Id) added in Phase 2
    FullName        NVARCHAR(120)     NOT NULL,
    Headline        NVARCHAR(180)     NULL,
    Location        NVARCHAR(120)     NULL,
    ExperienceYears DECIMAL(4,1)      NOT NULL DEFAULT (0),
    Education       NVARCHAR(200)     NULL,
    CreatedAt       DATETIME2         NOT NULL DEFAULT (SYSUTCDATETIME()),
    UpdatedAt       DATETIME2         NULL,
    CONSTRAINT UQ_CandidateProfiles_UserId UNIQUE (UserId)
);
GO

-- 2. Job Postings
CREATE TABLE dbo.Jobs
(
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RecruiterId     NVARCHAR(450)     NOT NULL, -- FK -> AspNetUsers(Id) added in Phase 2
    Title           NVARCHAR(150)     NOT NULL,
    Department      NVARCHAR(100)     NOT NULL,
    Location        NVARCHAR(120)     NOT NULL,
    WorkMode        NVARCHAR(30)      NOT NULL DEFAULT ('Hybrid'),
    EmploymentType  NVARCHAR(30)      NOT NULL DEFAULT ('Full-Time'),
    ExperienceLevel NVARCHAR(60)      NULL,
    SalaryRange     NVARCHAR(80)      NULL,
    Description     NVARCHAR(MAX)     NOT NULL,
    Status          NVARCHAR(30)      NOT NULL DEFAULT ('Draft'),
    PostedDate      DATETIME2         NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT CK_Jobs_Status CHECK (Status IN ('Draft', 'Open', 'Closed'))
);
GO

CREATE INDEX IX_Jobs_Status_PostedDate ON dbo.Jobs (Status, PostedDate DESC);
GO

-- 3. Canonical Skills Catalog
CREATE TABLE dbo.Skills
(
    Id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name           NVARCHAR(100)     NOT NULL,
    NormalizedName NVARCHAR(100)     NOT NULL,
    Category       NVARCHAR(60)      NULL,
    CONSTRAINT UQ_Skills_NormalizedName UNIQUE (NormalizedName)
);
GO

-- 4. Job Required Skills (M:N)
CREATE TABLE dbo.JobSkills
(
    JobId       INT     NOT NULL,
    SkillId     INT     NOT NULL,
    Weight      TINYINT NOT NULL DEFAULT (1),
    IsMandatory BIT     NOT NULL DEFAULT (1),
    CONSTRAINT PK_JobSkills PRIMARY KEY (JobId, SkillId),
    CONSTRAINT FK_JobSkills_Jobs   FOREIGN KEY (JobId)   REFERENCES dbo.Jobs(Id)   ON DELETE CASCADE,
    CONSTRAINT FK_JobSkills_Skills FOREIGN KEY (SkillId) REFERENCES dbo.Skills(Id) ON DELETE CASCADE,
    CONSTRAINT CK_JobSkills_Weight CHECK (Weight BETWEEN 1 AND 5)
);
GO

-- 5. Uploaded Resumes (Phase 3)
CREATE TABLE dbo.Resumes
(
    Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CandidateProfileId INT               NOT NULL,
    OriginalFileName   NVARCHAR(260)     NOT NULL,
    StoredFileName     NVARCHAR(260)     NOT NULL, -- GUID-based name on disk/blob
    FileType           NVARCHAR(10)      NOT NULL,
    FileSizeBytes      BIGINT            NOT NULL,
    ExtractedText      NVARCHAR(MAX)     NULL,
    UploadedAt         DATETIME2         NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Resumes_CandidateProfiles FOREIGN KEY (CandidateProfileId)
        REFERENCES dbo.CandidateProfiles(Id) ON DELETE CASCADE,
    CONSTRAINT CK_Resumes_FileType CHECK (FileType IN ('.pdf', '.docx')),
    CONSTRAINT UQ_Resumes_StoredFileName UNIQUE (StoredFileName)
);
GO

CREATE INDEX IX_Resumes_CandidateProfileId ON dbo.Resumes (CandidateProfileId);
GO

-- 6. Extracted Resume Skills (Phase 3)
CREATE TABLE dbo.ResumeSkills
(
    ResumeId   INT          NOT NULL,
    SkillId    INT          NOT NULL,
    Confidence DECIMAL(4,2) NOT NULL DEFAULT (1.00),
    CONSTRAINT PK_ResumeSkills PRIMARY KEY (ResumeId, SkillId),
    CONSTRAINT FK_ResumeSkills_Resumes FOREIGN KEY (ResumeId) REFERENCES dbo.Resumes(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ResumeSkills_Skills  FOREIGN KEY (SkillId)  REFERENCES dbo.Skills(Id)  ON DELETE CASCADE
);
GO

-- 7. Applications (Phase 2 / Phase 4)
CREATE TABLE dbo.Applications
(
    Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    JobId              INT               NOT NULL,
    CandidateProfileId INT               NOT NULL,
    ResumeId           INT               NOT NULL,
    Status             NVARCHAR(30)      NOT NULL DEFAULT ('New'),
    AppliedDate        DATETIME2         NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Applications_Jobs              FOREIGN KEY (JobId)              REFERENCES dbo.Jobs(Id)              ON DELETE NO ACTION,
    CONSTRAINT FK_Applications_CandidateProfiles FOREIGN KEY (CandidateProfileId) REFERENCES dbo.CandidateProfiles(Id) ON DELETE NO ACTION,
    CONSTRAINT FK_Applications_Resumes           FOREIGN KEY (ResumeId)           REFERENCES dbo.Resumes(Id)           ON DELETE NO ACTION,
    CONSTRAINT UQ_Applications_Job_Candidate UNIQUE (JobId, CandidateProfileId),
    CONSTRAINT CK_Applications_Status CHECK (Status IN ('New', 'In Review', 'Shortlisted', 'Interview', 'Rejected', 'Hired'))
);
GO

CREATE INDEX IX_Applications_JobId_Status ON dbo.Applications (JobId, Status);
GO

-- 8. AI Screening & Matching Results (Phase 4)
CREATE TABLE dbo.ScreeningResults
(
    Id                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ApplicationId     INT               NOT NULL,
    MatchScore        DECIMAL(5,2)      NOT NULL,
    MatchedSkillsJson NVARCHAR(MAX)     NULL,
    MissingSkillsJson NVARCHAR(MAX)     NULL,
    AiSummary         NVARCHAR(1500)    NULL,
    ModelUsed         NVARCHAR(80)      NULL,
    ScreenedAt        DATETIME2         NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_ScreeningResults_Applications FOREIGN KEY (ApplicationId)
        REFERENCES dbo.Applications(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_ScreeningResults_ApplicationId UNIQUE (ApplicationId),
    CONSTRAINT CK_ScreeningResults_MatchScore CHECK (MatchScore BETWEEN 0 AND 100)
);
GO

CREATE INDEX IX_ScreeningResults_MatchScore ON dbo.ScreeningResults (MatchScore DESC);
GO

-- Seed Starter Skills Taxonomy (Optional reference for Phase 2)
INSERT INTO dbo.Skills (Name, NormalizedName, Category)
VALUES
    ('C#', 'c#', 'Language'),
    ('ASP.NET Core', 'asp.net core', 'Framework'),
    ('Entity Framework Core', 'entity framework core', 'ORM'),
    ('SQL Server', 'sql server', 'Database'),
    ('Bootstrap', 'bootstrap', 'Frontend'),
    ('HTML5', 'html5', 'Frontend'),
    ('CSS3', 'css3', 'Frontend'),
    ('JavaScript', 'javascript', 'Language'),
    ('Python', 'python', 'Language'),
    ('NLP', 'nlp', 'AI/ML'),
    ('REST APIs', 'rest apis', 'Architecture');
GO
