# SmartATS — Phase 1: Project Requirements & Objectives

**Project Title:** SmartATS — AI-Powered Resume Screening & Applicant Tracking System  
**Technology Stack:** ASP.NET Core MVC (.NET 8), C#, SQL Server, Entity Framework Core, HTML5, CSS3, Bootstrap 5, AI Integration  
**Current Phase:** Phase 1 — Project Planning and Initial Setup (24–29 December)

---

## 1. Problem Statement
Recruiters spend substantial time manually reviewing resumes across PDF and DOCX files, often relying on inconsistent keyword scanning. SmartATS streamlines hiring by parsing resumes into structured profiles, comparing candidate skills against job descriptions, generating transparent match scores, and presenting ranked candidates inside a clean recruiter dashboard.

## 2. Project Objectives
1. Automate initial resume screening to reduce manual effort and time-to-shortlist.
2. Support structured parsing of candidate resumes uploaded in PDF and DOCX formats.
3. Compare candidate skills, experience, and education against job requirements with clear match scores.
4. Display matched skills, missing skills, and concise AI-generated screening summaries for recruiters.
5. Provide role-separated workspaces for Recruiters and Candidates backed by ASP.NET Core Identity and SQL Server.
6. Deliver a responsive, modern Bootstrap 5 interface across desktop and mobile viewports.

## 3. Target User Roles
| Role | Primary Responsibilities | Target Phase |
|---|---|---|
| **Recruiter** | Create/manage jobs, review AI-ranked applicants, inspect matched/missing skills, shortlist candidates | Phase 1 UI, Phase 2 Auth & Jobs, Phase 4 AI |
| **Candidate** | Manage profile, browse open roles, upload PDF/DOCX resumes, apply to jobs | Phase 2 Auth & Profile, Phase 3 Upload |
| **Admin** *(optional)* | Manage system roles, skill taxonomy, and platform oversight | Phase 2+ |

## 4. Functional Requirements (by Phase)
- **Phase 1 — Planning & Initial Setup (Current)**
  - Visual Studio 2022–compatible ASP.NET Core MVC solution (`SmartATS.sln`).
  - Attractive Home page, Recruiter Dashboard, Jobs preview, Candidates directory, Architecture & DB Design page, and Sign In / Register UI previews.
  - Persistent navigation and responsive layout.
  - Finalized requirements, system architecture, and relational database design documents.
- **Phase 2 — Database Design & Authentication**
  - SQL Server connectivity and Entity Framework Core `ApplicationDbContext`.
  - ASP.NET Core Identity authentication with `Recruiter` and `Candidate` roles.
  - Full CRUD for Job Postings and Candidate Profiles.
- **Phase 3 — Resume Uploading & Information Extraction**
  - Upload `.pdf` and `.docx` resumes with MIME/extension/size validation.
  - Extract raw text and structured fields (contact info, education, experience, technical skills).
  - Persist parsed resume records in SQL Server.
- **Phase 4 — AI-Based Resume Screening & Matching**
  - Compare candidate skills with job requirements using weighted scoring + AI semantic analysis.
  - Generate rankings, matched/missing skill breakdowns, and recruiter screening summaries.
- **Phase 5 — Testing, Bug Fixing & Documentation**
  - End-to-end testing of auth, uploads, extraction, scoring, performance tuning, and documentation.
- **Phase 6 — Final Improvements & Submission**
  - Final QA polish, project report, presentation (PPT), screenshots, and live demonstration readiness.

## 5. Non-Functional Requirements
- **Security:** Role-based authorization, hashed passwords (Identity), anti-forgery tokens, safe GUID filenames, parameterized EF Core queries.
- **Performance:** Indexed foreign keys in SQL Server, async I/O for uploads and AI integration, server-side pagination in Phase 2+.
- **Maintainability:** Layered MVC architecture (`Controllers` → `Services` → `Data`), ViewModels decoupled from entities, dependency injection.
- **Reliability:** Graceful error pages, HTTP status code handling, validation feedback, and fallback summaries if AI APIs fail.
- **Usability & Accessibility:** Clear typography hierarchy, high-contrast status chips, semantic HTML, responsive mobile sidebar drawer.

## 6. Phase 1 Scope Boundary
**In Scope:** Solution setup, layout, navigation, responsive UI pages, client-side sample filtering/modals, architecture & SQL schema design.  
**Out of Scope (Scheduled):** Live SQL Server migrations, user authentication persistence, PDF/DOCX file uploads, live AI API calls.
