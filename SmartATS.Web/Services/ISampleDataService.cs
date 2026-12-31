using SmartATS.Web.Models;

namespace SmartATS.Web.Services;

/// <summary>
/// Provides Phase 1 in-memory sample data for UI scaffolding and demonstration.
/// In Phase 2, this will be replaced by Entity Framework Core + SQL Server services.
/// </summary>
public interface ISampleDataService
{
    IReadOnlyList<JobSummary> GetJobs();
    IReadOnlyList<CandidateSummary> GetCandidates();
    IReadOnlyList<PipelineStage> GetPipelineStages();
    IReadOnlyList<DevelopmentPhase> GetDevelopmentPhases();
    IReadOnlyList<DatabaseTableSpec> GetDatabaseTables();
    IReadOnlyList<string> GetProjectObjectives();
    IReadOnlyList<string> GetNonFunctionalRequirements();
}
