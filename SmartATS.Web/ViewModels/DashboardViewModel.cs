using SmartATS.Web.Models;

namespace SmartATS.Web.ViewModels;

public class DashboardViewModel
{
    public int TotalApplicants { get; set; }
    public int ActiveJobs { get; set; }
    public int ShortlistedCandidates { get; set; }
    public int AverageMatchScore { get; set; }
    public IReadOnlyList<PipelineStage> PipelineStages { get; set; } = Array.Empty<PipelineStage>();
    public IReadOnlyList<CandidateSummary> RecentCandidates { get; set; } = Array.Empty<CandidateSummary>();
    public IReadOnlyList<JobSummary> ActiveJobList { get; set; } = Array.Empty<JobSummary>();
    public IReadOnlyList<DevelopmentPhase> RoadmapPhases { get; set; } = Array.Empty<DevelopmentPhase>();
}
