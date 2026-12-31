# SmartATS — Database Design (SQL Server)

> **Status:** Prepared in Phase 1 as the relational blueprint. Physical SQL Server tables and Entity Framework Core migrations will be implemented in **Phase 2** (with parsing & screening tables finalized in **Phases 3–4**).  
> Draft T-SQL DDL: [SmartATS_Schema_Draft.sql](../database/SmartATS_Schema_Draft.sql)

## 1. Entity-Relationship Diagram

```mermaid
erDiagram
    USERS ||--o| CANDIDATE_PROFILES : "has profile"
    USERS ||--o{ JOBS : "posts (Recruiter)"
    JOBS ||--o{ JOB_SKILLS : "requires"
    SKILLS ||--o{ JOB_SKILLS : "referenced by"
    CANDIDATE_PROFILES ||--o{ RESUMES : "uploads"
    RESUMES ||--o{ RESUME_SKILLS : "contains"
    SKILLS ||--o{ RESUME_SKILLS : "detected as"
    JOBS ||--o{ APPLICATIONS : "receives"
    CANDIDATE_PROFILES ||--o{ APPLICATIONS : "submits"
    RESUMES ||--o{ APPLICATIONS : "attached to"
    APPLICATIONS ||--o| SCREENING_RESULTS : "evaluated by"
```

## 2. Table Overview

| Table | Purpose | Target Phase |
|---|---|---|
| `AspNetUsers` / `AspNetRoles` | ASP.NET Core Identity accounts & `Recruiter` / `Candidate` roles | Phase 2 |
| `CandidateProfiles` | Candidate headline, years of experience, education, location | Phase 2 |
| `Jobs` | Recruiter-managed job postings, descriptions, salary range, status | Phase 2 |
| `Skills` | Canonical normalized skill catalog | Phase 2 |
| `JobSkills` | M:N bridge between `Jobs` and `Skills` with priority `Weight` | Phase 2 |
| `Resumes` | Uploaded PDF/DOCX metadata, safe stored filename, extracted text | Phase 3 |
| `ResumeSkills` | M:N bridge linking extracted resume skills with confidence score | Phase 3 |
| `Applications` | Candidate job submissions linking `Jobs`, `CandidateProfiles`, `Resumes` | Phase 2 / 4 |
| `ScreeningResults` | Calculated match score (0–100), matched/missing skill JSON, AI summary | Phase 4 |

## 3. Design & Indexing Guidelines
- **Normalization:** 3NF taxonomy using canonical `Skills` prevents duplicate casing (`"c#"` vs `"C#"`) during skill matching.
- **Unique Constraints:**
  - `UX_CandidateProfiles_UserId` enforces 1:1 profile per user.
  - `UX_Skills_NormalizedName` ensures case-insensitive uniqueness.
  - `UX_Applications_Job_Candidate` prevents duplicate active applications for the same role.
- **Foreign Key Indexes:** Index `Jobs(RecruiterId, Status)`, `Resumes(CandidateProfileId)`, `Applications(JobId, Status)`, and `ScreeningResults(MatchScore DESC)` for fast dashboard sorting.
- **Security:** Never store original user filenames directly on disk; generate GUID-based `StoredFileName` values and validate allowed extensions (`.pdf`, `.docx`).
