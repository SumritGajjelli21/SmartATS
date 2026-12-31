# SmartATS — AI-Powered Resume Screening & Applicant Tracking System

**Current Status:** Phase 1 — Project Planning and Initial Setup (24–29 December)

SmartATS is an ASP.NET Core MVC web application designed to streamline recruitment by parsing candidate resumes, comparing skills with job requirements, calculating match scores, and ranking applicants in a modern recruiter dashboard.

## Phase 1 Deliverables Completed
- [x] Finalized project requirements, objectives, and non-functional requirements ([docs/PHASE1_REQUIREMENTS.md](docs/PHASE1_REQUIREMENTS.md))
- [x] Visual Studio 2022–compatible ASP.NET Core MVC solution (`SmartATS.sln`, targeting `.NET 8.0`)
- [x] Modern responsive UI layout built with HTML5, CSS3, Bootstrap 5, and Bootstrap Icons
- [x] Home page, Recruiter Dashboard (KPIs, pipeline funnel, filterable AI-ranked candidate table, inspect modal), Job Postings preview, Candidates Directory, Sign In/Register UI previews, and Architecture & DB Design page
- [x] System architecture blueprint ([docs/SYSTEM_ARCHITECTURE.md](docs/SYSTEM_ARCHITECTURE.md))
- [x] Relational SQL Server database design ([docs/DATABASE_DESIGN.md](docs/DATABASE_DESIGN.md)) and draft DDL script ([database/SmartATS_Schema_Draft.sql](database/SmartATS_Schema_Draft.sql))
- [x] Working navigation across all pages plus custom error / 404 handling

## Important Note on Phase 1 Data
Phase 1 intentionally uses **zero external NuGet dependencies** and an **in-memory sample data service** (`ISampleDataService` / `SampleDataService`) so the solution opens and builds immediately in Visual Studio 2022 without requiring a running SQL Server instance.

Database persistence, ASP.NET Core Identity authentication, PDF/DOCX resume extraction, and AI matching integration are scheduled for Phases 2–4.

## How to Run

### Option A: Visual Studio 2022 (Recommended)
1. Open `SmartATS.sln` in Visual Studio 2022 (17.8+ with the **ASP.NET and web development** workload and **.NET 8.0 SDK**).
2. Ensure `SmartATS.Web` is set as the Startup Project.
3. Press **F5** (or **Ctrl+F5**) to launch the application.

### Option B: .NET CLI
```powershell
dotnet restore
dotnet build
dotnet run --project SmartATS.Web
```
Then open `https://localhost:7210` or `http://localhost:5210` (configured in `SmartATS.Web/Properties/launchSettings.json`).

## Routes Included in Phase 1
| Route | Page | Purpose |
|---|---|---|
| `/` | Home | Landing page, hero AI screening preview, capabilities, workflow, timeline |
| `/Dashboard` | Recruiter Dashboard | KPIs, pipeline funnel, active jobs, searchable/filterable candidate ranking table + modal |
| `/Jobs` | Job Postings | Active & draft job requisitions + Phase 2 create-job preview modal |
| `/Candidates` | Candidates Directory | Searchable candidate profile cards with match rings and matched/missing skills |
| `/Architecture` | Architecture & DB | Objectives, layered architecture diagram, planned SQL Server schema, 6-phase roadmap |
| `/Account/Login` | Sign In Preview | Split-screen recruiter/candidate sign-in preview (Phase 2 Identity) |
| `/Account/Register` | Register Preview | Account creation preview (Phase 2 Identity) |
| `/Home/Privacy` | Privacy Policy | Sample data & planned data protection notice |

## Development Timeline
| Phase | Development Activity | Duration | Status |
|---|---|---|---|
| Phase 1 | Project Planning and Initial Setup | 24–29 December | **In Progress** |
| Phase 2 | Database Design and Authentication | 30 December – 5 January | Planned |
| Phase 3 | Resume Uploading and Information Extraction | 6–11 January | Planned |
| Phase 4 | AI-Based Resume Screening and Matching | 12–16 January | Planned |
| Phase 5 | Testing, Bug Fixing and Documentation | 17–22 January | Planned |
| Phase 6 | Final Improvements and Submission | 23–31 January | Planned |

## Next Steps (Phase 2 Handoff)
1. Install NuGet packages in `SmartATS.Web`:
   - `Microsoft.EntityFrameworkCore.SqlServer`
   - `Microsoft.EntityFrameworkCore.Tools`
   - `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
2. Configure `ConnectionStrings:DefaultConnection` in `appsettings.json` (or `dotnet user-secrets`) for your SQL Server / LocalDB instance.
3. Implement `ApplicationDbContext` and entity classes matching [docs/DATABASE_DESIGN.md](docs/DATABASE_DESIGN.md) and run `Add-Migration InitialCreate` / `Update-Database`.
4. Replace `ISampleDataService` with EF Core–backed services and enable authentication for Recruiters and Candidates.
"# SmartATS" 
