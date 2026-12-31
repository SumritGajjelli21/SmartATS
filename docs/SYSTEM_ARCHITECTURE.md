# SmartATS — System Architecture

## 1. High-Level Layered Architecture

```mermaid
flowchart TD
    subgraph L1["Layer 1: Presentation (Phase 1)"]
        V["Razor Views (.cshtml)"]
        B["Bootstrap 5 + site.css"]
        J["Client JavaScript (site.js)"]
    end

    subgraph L2["Layer 2: Web & MVC Layer (Phases 1–2)"]
        C["MVC Controllers"]
        VM["ViewModels / DTOs"]
        ID["ASP.NET Core Identity & Roles"]
    end

    subgraph L3["Layer 3: Application & AI Services (Phases 3–4)"]
        RP["Resume Parser Service (PDF / DOCX)"]
        SM["Skill Matching & Scoring Engine"]
        AI["AI Screening Summary Service"]
    end

    subgraph L4["Layer 4: Data Access & Storage (Phase 2)"]
        EF["Entity Framework Core (ApplicationDbContext)"]
        SQL[("SQL Server Database")]
        FS[("Resume File Storage")]
    end

    V --> C
    J --> C
    C --> VM
    C --> ID
    C --> RP
    C --> SM
    SM --> AI
    C --> EF
    RP --> EF
    RP --> FS
    SM --> EF
    EF --> SQL
```

## 2. Solution Folder Structure

```text
SmartATS/
├── SmartATS.sln
├── README.md
├── database/
│   └── SmartATS_Schema_Draft.sql
├── docs/
│   ├── PHASE1_REQUIREMENTS.md
│   ├── SYSTEM_ARCHITECTURE.md
│   └── DATABASE_DESIGN.md
└── SmartATS.Web/
    ├── Program.cs
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Properties/launchSettings.json
    ├── Controllers/
    │   ├── HomeController.cs
    │   ├── DashboardController.cs
    │   ├── JobsController.cs
    │   ├── CandidatesController.cs
    │   ├── ArchitectureController.cs
    │   └── AccountController.cs
    ├── Models/
    ├── ViewModels/
    ├── Services/
    │   ├── ISampleDataService.cs   (Phase 1 in-memory provider)
    │   └── SampleDataService.cs
    ├── Views/
    └── wwwroot/
        ├── css/site.css
        ├── js/site.js
        └── images/logo-mark.svg
```

## 3. Dependency Injection Transition Plan
- **Phase 1:** `Program.cs` registers `ISampleDataService` → `SampleDataService` (singleton in-memory sample dataset).
- **Phase 2:** Add `ApplicationDbContext` (`UseSqlServer`), ASP.NET Core Identity (`AddIdentity`), and scoped services (`IJobService`, `ICandidateService`).
- **Phase 3:** Add `IResumeParserService` using `UglyToad.PdfPig` (PDF) and `DocumentFormat.OpenXml` (DOCX).
- **Phase 4:** Add `IScreeningService` combining deterministic skill-overlap scoring with an AI provider behind a typed `HttpClient` configured through `AiSettings` in `appsettings.json` / user secrets.

## 4. Request Lifecycle
1. User navigates to route (e.g., `/Dashboard`).
2. ASP.NET Core MVC routing dispatches to `DashboardController.Index()`.
3. Controller retrieves domain/sample data through injected service interface (`ISampleDataService` in Phase 1).
4. Controller maps data into a strongly typed `DashboardViewModel`.
5. Razor renders `Views/Dashboard/Index.cshtml` inside `Views/Shared/_DashboardLayout.cshtml`.
6. Bootstrap 5 + `site.css` + `site.js` provide responsive layout, live client-side filtering, and modal previews.
