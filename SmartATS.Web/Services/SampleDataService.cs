using SmartATS.Web.Models;

namespace SmartATS.Web.Services;

public class SampleDataService : ISampleDataService
{
    private static readonly List<JobSummary> Jobs = new()
    {
        new JobSummary
        {
            Id = 1,
            Title = "ASP.NET Core MVC Developer",
            Department = "Engineering",
            Location = "Bengaluru, IN",
            WorkMode = "Hybrid",
            EmploymentType = "Full-Time",
            ExperienceLevel = "2–4 Years",
            SalaryRange = "₹9L – ₹15L",
            Status = "Open",
            ApplicantCount = 34,
            ShortlistedCount = 8,
            AverageMatchScore = 84,
            PostedDate = new DateTime(2026, 12, 18),
            RequiredSkills = new() { "C#", "ASP.NET Core", "EF Core", "SQL Server", "Bootstrap", "REST APIs" },
            Summary = "Build and maintain scalable MVC web modules, EF Core data layers, and responsive Bootstrap interfaces."
        },
        new JobSummary
        {
            Id = 2,
            Title = "AI & NLP Integration Engineer",
            Department = "AI Platform",
            Location = "Hyderabad, IN",
            WorkMode = "Remote",
            EmploymentType = "Full-Time",
            ExperienceLevel = "3–5 Years",
            SalaryRange = "₹14L – ₹22L",
            Status = "Open",
            ApplicantCount = 21,
            ShortlistedCount = 5,
            AverageMatchScore = 79,
            PostedDate = new DateTime(2026, 12, 20),
            RequiredSkills = new() { "Python", "NLP", "LLMs", "C#", "REST APIs", "Vector Search" },
            Summary = "Design resume parsing, semantic skill matching, and explainable candidate ranking pipelines."
        },
        new JobSummary
        {
            Id = 3,
            Title = "Full Stack .NET Engineer",
            Department = "Engineering",
            Location = "Pune, IN",
            WorkMode = "Hybrid",
            EmploymentType = "Full-Time",
            ExperienceLevel = "3–6 Years",
            SalaryRange = "₹12L – ₹18L",
            Status = "Open",
            ApplicantCount = 29,
            ShortlistedCount = 6,
            AverageMatchScore = 81,
            PostedDate = new DateTime(2026, 12, 21),
            RequiredSkills = new() { "C#", "ASP.NET Core", "SQL Server", "JavaScript", "HTML/CSS", "Git" },
            Summary = "Deliver end-to-end features across recruiter dashboards, candidate portals, and backend APIs."
        },
        new JobSummary
        {
            Id = 4,
            Title = "SQL Server Database Developer",
            Department = "Data Engineering",
            Location = "Mumbai, IN",
            WorkMode = "On-Site",
            EmploymentType = "Full-Time",
            ExperienceLevel = "2–5 Years",
            SalaryRange = "₹8L – ₹14L",
            Status = "Open",
            ApplicantCount = 17,
            ShortlistedCount = 3,
            AverageMatchScore = 76,
            PostedDate = new DateTime(2026, 12, 22),
            RequiredSkills = new() { "SQL Server", "T-SQL", "Indexing", "Schema Design", "EF Core" },
            Summary = "Own relational schema normalization, query optimization, backups, and EF Core migration reviews."
        },
        new JobSummary
        {
            Id = 5,
            Title = "Frontend UI Developer (Bootstrap)",
            Department = "Product Design",
            Location = "Remote, IN",
            WorkMode = "Remote",
            EmploymentType = "Full-Time",
            ExperienceLevel = "1–3 Years",
            SalaryRange = "₹6L – ₹10L",
            Status = "Open",
            ApplicantCount = 27,
            ShortlistedCount = 2,
            AverageMatchScore = 86,
            PostedDate = new DateTime(2026, 12, 23),
            RequiredSkills = new() { "HTML5", "CSS3", "Bootstrap 5", "JavaScript", "Accessibility", "Figma" },
            Summary = "Craft responsive, accessible layouts and reusable dashboard components for recruiters and candidates."
        },
        new JobSummary
        {
            Id = 6,
            Title = "QA Automation Engineer",
            Department = "Quality",
            Location = "Chennai, IN",
            WorkMode = "Hybrid",
            EmploymentType = "Full-Time",
            ExperienceLevel = "2–4 Years",
            SalaryRange = "₹7L – ₹12L",
            Status = "Draft",
            ApplicantCount = 0,
            ShortlistedCount = 0,
            AverageMatchScore = 0,
            PostedDate = new DateTime(2026, 12, 24),
            RequiredSkills = new() { "Playwright", "C#", "xUnit", "SQL", "API Testing" },
            Summary = "Automated regression testing for authentication, resume upload validation, and AI ranking accuracy."
        }
    };

    private static readonly List<CandidateSummary> Candidates = new()
    {
        new CandidateSummary
        {
            Id = 101,
            FullName = "Aarav Sharma",
            Initials = "AS",
            AvatarColor = "#4f46e5",
            Email = "aarav.sharma@example.com",
            Location = "Bengaluru, IN",
            AppliedRole = "ASP.NET Core MVC Developer",
            JobId = 1,
            ExperienceYears = 4,
            Education = "B.Tech in Computer Science",
            MatchScore = 94,
            Status = "Shortlisted",
            AppliedDate = new DateTime(2026, 12, 26),
            ResumeFileName = "Aarav_Sharma_DotNet_Resume.pdf",
            MatchedSkills = new() { "C#", "ASP.NET Core", "EF Core", "SQL Server", "Bootstrap" },
            MissingSkills = new() { "REST APIs" },
            ScreeningSummary = "Strong backend .NET profile with production EF Core migrations, SQL Server indexing experience, and responsive MVC dashboards."
        },
        new CandidateSummary
        {
            Id = 102,
            FullName = "Priya Nair",
            Initials = "PN",
            AvatarColor = "#7c3aed",
            Email = "priya.nair@example.com",
            Location = "Hyderabad, IN",
            AppliedRole = "AI & NLP Integration Engineer",
            JobId = 2,
            ExperienceYears = 4,
            Education = "M.Tech in Data Science",
            MatchScore = 91,
            Status = "Interview",
            AppliedDate = new DateTime(2026, 12, 25),
            ResumeFileName = "Priya_Nair_AI_Resume.pdf",
            MatchedSkills = new() { "Python", "NLP", "LLMs", "REST APIs", "Vector Search" },
            MissingSkills = new() { "C#" },
            ScreeningSummary = "Delivered document extraction and semantic ranking pipelines in production. Minor ramp-up needed on C# service wrappers."
        },
        new CandidateSummary
        {
            Id = 103,
            FullName = "Rohan Kulkarni",
            Initials = "RK",
            AvatarColor = "#0d9488",
            Email = "rohan.kulkarni@example.com",
            Location = "Pune, IN",
            AppliedRole = "Full Stack .NET Engineer",
            JobId = 3,
            ExperienceYears = 5,
            Education = "B.E. in Information Technology",
            MatchScore = 88,
            Status = "Shortlisted",
            AppliedDate = new DateTime(2026, 12, 25),
            ResumeFileName = "Rohan_Kulkarni_FullStack.docx",
            MatchedSkills = new() { "C#", "ASP.NET Core", "SQL Server", "JavaScript", "Git" },
            MissingSkills = new() { "HTML/CSS" },
            ScreeningSummary = "Well-rounded engineer experienced with enterprise HR workflows, clean MVC architecture, and CI/CD branching practices."
        },
        new CandidateSummary
        {
            Id = 104,
            FullName = "Ananya Deshmukh",
            Initials = "AD",
            AvatarColor = "#db2777",
            Email = "ananya.deshmukh@example.com",
            Location = "Mumbai, IN",
            AppliedRole = "Frontend UI Developer (Bootstrap)",
            JobId = 5,
            ExperienceYears = 3,
            Education = "B.Sc. in Computer Science",
            MatchScore = 86,
            Status = "Shortlisted",
            AppliedDate = new DateTime(2026, 12, 24),
            ResumeFileName = "Ananya_Deshmukh_UI.pdf",
            MatchedSkills = new() { "HTML5", "CSS3", "Bootstrap 5", "JavaScript", "Figma" },
            MissingSkills = new() { "Accessibility" },
            ScreeningSummary = "Clean portfolio of responsive SaaS admin panels and reusable Bootstrap 5 component libraries with strong visual polish."
        },
        new CandidateSummary
        {
            Id = 105,
            FullName = "Vikram Mehta",
            Initials = "VM",
            AvatarColor = "#ea580c",
            Email = "vikram.mehta@example.com",
            Location = "Bengaluru, IN",
            AppliedRole = "ASP.NET Core MVC Developer",
            JobId = 1,
            ExperienceYears = 3,
            Education = "MCA",
            MatchScore = 81,
            Status = "In Review",
            AppliedDate = new DateTime(2026, 12, 24),
            ResumeFileName = "Vikram_Mehta_CV.pdf",
            MatchedSkills = new() { "C#", "ASP.NET Core", "SQL Server", "Bootstrap" },
            MissingSkills = new() { "EF Core", "REST APIs" },
            ScreeningSummary = "Solid fundamentals in ASP.NET Core MVC and Razor views; primarily used ADO.NET so EF Core onboarding recommended."
        },
        new CandidateSummary
        {
            Id = 106,
            FullName = "Sneha Reddy",
            Initials = "SR",
            AvatarColor = "#0284c7",
            Email = "sneha.reddy@example.com",
            Location = "Mumbai, IN",
            AppliedRole = "SQL Server Database Developer",
            JobId = 4,
            ExperienceYears = 4,
            Education = "B.Tech in IT",
            MatchScore = 79,
            Status = "In Review",
            AppliedDate = new DateTime(2026, 12, 23),
            ResumeFileName = "Sneha_Reddy_DBA.docx",
            MatchedSkills = new() { "SQL Server", "T-SQL", "Indexing", "Schema Design" },
            MissingSkills = new() { "EF Core" },
            ScreeningSummary = "Strong relational modeling and stored-procedure tuning background with clear documentation of indexing benchmarks."
        },
        new CandidateSummary
        {
            Id = 107,
            FullName = "Kabir Verma",
            Initials = "KV",
            AvatarColor = "#059669",
            Email = "kabir.verma@example.com",
            Location = "Delhi, IN",
            AppliedRole = "Full Stack .NET Engineer",
            JobId = 3,
            ExperienceYears = 2,
            Education = "B.Tech in Software Engineering",
            MatchScore = 72,
            Status = "New",
            AppliedDate = new DateTime(2026, 12, 26),
            ResumeFileName = "Kabir_Verma_Resume.pdf",
            MatchedSkills = new() { "C#", "JavaScript", "HTML/CSS", "Git" },
            MissingSkills = new() { "ASP.NET Core", "SQL Server" },
            ScreeningSummary = "Promising early-career developer with strong frontend discipline and foundational C# OOP coursework."
        },
        new CandidateSummary
        {
            Id = 108,
            FullName = "Meera Iyer",
            Initials = "MI",
            AvatarColor = "#64748b",
            Email = "meera.iyer@example.com",
            Location = "Kochi, IN",
            AppliedRole = "AI & NLP Integration Engineer",
            JobId = 2,
            ExperienceYears = 2,
            Education = "B.Tech in AI & ML",
            MatchScore = 64,
            Status = "New",
            AppliedDate = new DateTime(2026, 12, 26),
            ResumeFileName = "Meera_Iyer_NLP.pdf",
            MatchedSkills = new() { "Python", "NLP", "REST APIs" },
            MissingSkills = new() { "LLMs", "C#", "Vector Search" },
            ScreeningSummary = "Good academic NLP exposure including resume keyword extraction; lacks production LLM orchestration experience."
        }
    };

    private static readonly List<PipelineStage> Stages = new()
    {
        new PipelineStage { Label = "New Applications", Count = 128, Percentage = 100, ColorClass = "stage-indigo" },
        new PipelineStage { Label = "AI Screened", Count = 96, Percentage = 75, ColorClass = "stage-violet" },
        new PipelineStage { Label = "In Review", Count = 54, Percentage = 42, ColorClass = "stage-teal" },
        new PipelineStage { Label = "Shortlisted", Count = 24, Percentage = 19, ColorClass = "stage-emerald" },
        new PipelineStage { Label = "Interview Scheduled", Count = 11, Percentage = 9, ColorClass = "stage-amber" }
    };

    private static readonly List<DevelopmentPhase> Phases = new()
    {
        new DevelopmentPhase
        {
            Number = 1,
            Title = "Project Planning and Initial Setup",
            Duration = "24–29 December",
            Status = "In Progress",
            Deliverables = new()
            {
                "Finalize project requirements and objectives",
                "Set up the ASP.NET Core MVC project in Visual Studio 2022",
                "Design the initial website layout and user interface",
                "Create the home page and recruiter dashboard",
                "Prepare the system architecture and database design",
                "Create basic navigation between website pages"
            },
            ExpectedOutcome = "A basic working website with an attractive home page and dashboard."
        },
        new DevelopmentPhase
        {
            Number = 2,
            Title = "Database Design and Authentication",
            Duration = "30 December – 5 January",
            Status = "Planned",
            Deliverables = new()
            {
                "Configure SQL Server database connectivity",
                "Implement Entity Framework Core",
                "Design tables for users, jobs, applications, resumes and skills",
                "Implement user registration and login functionality",
                "Create separate roles for recruiters and candidates",
                "Develop job posting and job management features",
                "Create candidate profile management functionality"
            },
            ExpectedOutcome = "A working database with user authentication, role management and basic job management features."
        },
        new DevelopmentPhase
        {
            Number = 3,
            Title = "Resume Uploading and Information Extraction",
            Duration = "6–11 January",
            Status = "Planned",
            Deliverables = new()
            {
                "Develop resume upload functionality (PDF and DOCX)",
                "Extract text and structured information from uploaded resumes",
                "Identify candidate details, education, experience and technical skills",
                "Store extracted resume information in the database",
                "Validate uploaded files and handle errors"
            },
            ExpectedOutcome = "Successfully upload resumes and extract important candidate information."
        },
        new DevelopmentPhase
        {
            Number = 4,
            Title = "AI-Based Resume Screening and Matching",
            Duration = "12–16 January",
            Status = "Planned",
            Deliverables = new()
            {
                "Develop the resume screening module",
                "Compare candidate skills with job requirements",
                "Implement matching score calculation and candidate rankings",
                "Display matched and missing skills",
                "Integrate AI-based analysis and generate recruiter screening summaries"
            },
            ExpectedOutcome = "Analyze resumes, calculate matching scores and rank candidates according to job requirements."
        },
        new DevelopmentPhase
        {
            Number = 5,
            Title = "Testing, Bug Fixing and Documentation",
            Duration = "17–22 January",
            Status = "Planned",
            Deliverables = new()
            {
                "Test all major modules including auth, uploads and scoring",
                "Fix errors and improve application performance",
                "Improve UI polish and mobile responsiveness",
                "Prepare project documentation and screenshots"
            },
            ExpectedOutcome = "A properly tested and functional SmartATS application."
        },
        new DevelopmentPhase
        {
            Number = 6,
            Title = "Final Improvements and Submission",
            Duration = "23–31 January",
            Status = "Planned",
            Deliverables = new()
            {
                "Complete remaining project functionality",
                "Perform final end-to-end testing",
                "Prepare final project report and presentation (PPT)",
                "Capture screenshots and prepare final live demo"
            },
            ExpectedOutcome = "A completed SmartATS project ready for final presentation and submission."
        }
    };

    private static readonly List<DatabaseTableSpec> DatabaseTables = new()
    {
        new DatabaseTableSpec
        {
            TableName = "Users & Roles (Identity)",
            Group = "Authentication",
            TargetPhase = "Phase 2",
            Description = "Stores recruiter and candidate accounts, password hashes, and role assignments via ASP.NET Core Identity.",
            Columns = new()
            {
                new() { Name = "Id", DataType = "NVARCHAR(450)", Constraint = "PK", Notes = "Unique user identifier" },
                new() { Name = "FullName", DataType = "NVARCHAR(120)", Constraint = "NOT NULL", Notes = "Display name" },
                new() { Name = "Email", DataType = "NVARCHAR(256)", Constraint = "UNIQUE, NOT NULL", Notes = "Login email" },
                new() { Name = "Role", DataType = "NVARCHAR(50)", Constraint = "FK -> AspNetRoles", Notes = "Recruiter / Candidate / Admin" },
                new() { Name = "CreatedAt", DataType = "DATETIME2", Constraint = "NOT NULL", Notes = "Account creation timestamp (UTC)" }
            }
        },
        new DatabaseTableSpec
        {
            TableName = "CandidateProfiles",
            Group = "Candidates",
            TargetPhase = "Phase 2",
            Description = "Extended professional profile linked 1:1 with a Candidate user account.",
            Columns = new()
            {
                new() { Name = "Id", DataType = "INT", Constraint = "PK, IDENTITY", Notes = "Profile ID" },
                new() { Name = "UserId", DataType = "NVARCHAR(450)", Constraint = "FK, UNIQUE", Notes = "References AspNetUsers(Id)" },
                new() { Name = "Headline", DataType = "NVARCHAR(180)", Constraint = "NULL", Notes = "Target role headline" },
                new() { Name = "ExperienceYears", DataType = "DECIMAL(4,1)", Constraint = "NOT NULL", Notes = "Total years of experience" },
                new() { Name = "Education", DataType = "NVARCHAR(200)", Constraint = "NULL", Notes = "Highest degree / institute" },
                new() { Name = "Location", DataType = "NVARCHAR(120)", Constraint = "NULL", Notes = "City, Country" }
            }
        },
        new DatabaseTableSpec
        {
            TableName = "Jobs",
            Group = "Recruitment",
            TargetPhase = "Phase 2",
            Description = "Job requisitions created and managed by recruiters.",
            Columns = new()
            {
                new() { Name = "Id", DataType = "INT", Constraint = "PK, IDENTITY", Notes = "Job ID" },
                new() { Name = "RecruiterId", DataType = "NVARCHAR(450)", Constraint = "FK", Notes = "Owner recruiter user" },
                new() { Name = "Title", DataType = "NVARCHAR(150)", Constraint = "NOT NULL", Notes = "Role title" },
                new() { Name = "Department", DataType = "NVARCHAR(100)", Constraint = "NOT NULL", Notes = "Team / department" },
                new() { Name = "Location", DataType = "NVARCHAR(120)", Constraint = "NOT NULL", Notes = "City / Remote" },
                new() { Name = "Status", DataType = "NVARCHAR(30)", Constraint = "NOT NULL", Notes = "Draft / Open / Closed" },
                new() { Name = "Description", DataType = "NVARCHAR(MAX)", Constraint = "NOT NULL", Notes = "Full JD text for AI matching" }
            }
        },
        new DatabaseTableSpec
        {
            TableName = "Skills & JobSkills",
            Group = "Taxonomy",
            TargetPhase = "Phase 2",
            Description = "Normalized skill catalog joined M:N with Jobs (and required weights).",
            Columns = new()
            {
                new() { Name = "SkillId", DataType = "INT", Constraint = "PK, IDENTITY", Notes = "Canonical skill ID" },
                new() { Name = "Name", DataType = "NVARCHAR(100)", Constraint = "UNIQUE, NOT NULL", Notes = "Normalized skill name" },
                new() { Name = "Category", DataType = "NVARCHAR(60)", Constraint = "NULL", Notes = "Language / Framework / DB / AI" },
                new() { Name = "Weight", DataType = "TINYINT", Constraint = "DEFAULT 1", Notes = "Priority weight in JobSkills" }
            }
        },
        new DatabaseTableSpec
        {
            TableName = "Resumes & ResumeSkills",
            Group = "Parsing",
            TargetPhase = "Phase 3",
            Description = "Uploaded PDF/DOCX metadata, extracted raw text, and normalized skills detected from parsing.",
            Columns = new()
            {
                new() { Name = "Id", DataType = "INT", Constraint = "PK, IDENTITY", Notes = "Resume ID" },
                new() { Name = "CandidateProfileId", DataType = "INT", Constraint = "FK", Notes = "Owning candidate" },
                new() { Name = "StoredFileName", DataType = "NVARCHAR(260)", Constraint = "NOT NULL", Notes = "Safe GUID-based storage name" },
                new() { Name = "FileType", DataType = "NVARCHAR(10)", Constraint = "CHECK (.pdf/.docx)", Notes = "Validated MIME/extension" },
                new() { Name = "ExtractedText", DataType = "NVARCHAR(MAX)", Constraint = "NULL", Notes = "Parsed plain text content" },
                new() { Name = "UploadedAt", DataType = "DATETIME2", Constraint = "NOT NULL", Notes = "Upload timestamp (UTC)" }
            }
        },
        new DatabaseTableSpec
        {
            TableName = "Applications & ScreeningResults",
            Group = "AI Screening",
            TargetPhase = "Phase 4",
            Description = "Links candidates to jobs and persists AI match scores, matched/missing skills, and recruiter summaries.",
            Columns = new()
            {
                new() { Name = "Id", DataType = "INT", Constraint = "PK, IDENTITY", Notes = "Application ID" },
                new() { Name = "JobId", DataType = "INT", Constraint = "FK -> Jobs", Notes = "Target job requisition" },
                new() { Name = "ResumeId", DataType = "INT", Constraint = "FK -> Resumes", Notes = "Submitted resume version" },
                new() { Name = "Status", DataType = "NVARCHAR(30)", Constraint = "NOT NULL", Notes = "New / In Review / Shortlisted / Interview" },
                new() { Name = "MatchScore", DataType = "DECIMAL(5,2)", Constraint = "0–100", Notes = "Calculated AI match score" },
                new() { Name = "AiSummary", DataType = "NVARCHAR(1500)", Constraint = "NULL", Notes = "Recruiter screening summary" }
            }
        }
    };

    private static readonly List<string> Objectives = new()
    {
        "Automate initial resume screening to reduce manual recruiter effort and time-to-shortlist.",
        "Support structured parsing of candidate resumes uploaded in PDF and DOCX formats.",
        "Compare candidate skills, experience, and education against job requirements with transparent match scores.",
        "Surface matched skills, missing skills, and concise AI-generated screening summaries for every applicant.",
        "Provide role-separated workspaces for Recruiters and Candidates built on ASP.NET Core MVC and SQL Server.",
        "Maintain a clean, responsive Bootstrap 5 UI that works seamlessly across desktop and mobile viewports."
    };

    private static readonly List<string> NonFunctional = new()
    {
        "Security: Role-based authorization, anti-forgery tokens, file extension/MIME validation, parameterized EF Core queries.",
        "Performance: Indexed SQL Server foreign keys, asynchronous I/O for uploads and AI calls, paginated candidate tables.",
        "Maintainability: Clean layered MVC architecture (Controllers → Services → Data Access) with dependency injection.",
        "Reliability: Structured error handling, friendly status pages, and safe fallback summaries when AI endpoints are unavailable.",
        "Usability: Consistent typography, accessible contrast ratios, clear visual hierarchy, and keyboard-friendly modals."
    };

    public IReadOnlyList<JobSummary> GetJobs() => Jobs;
    public IReadOnlyList<CandidateSummary> GetCandidates() => Candidates;
    public IReadOnlyList<PipelineStage> GetPipelineStages() => Stages;
    public IReadOnlyList<DevelopmentPhase> GetDevelopmentPhases() => Phases;
    public IReadOnlyList<DatabaseTableSpec> GetDatabaseTables() => DatabaseTables;
    public IReadOnlyList<string> GetProjectObjectives() => Objectives;
    public IReadOnlyList<string> GetNonFunctionalRequirements() => NonFunctional;
}
