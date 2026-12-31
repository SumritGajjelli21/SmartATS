using SmartATS.Web.Models;

namespace SmartATS.Web.ViewModels;

public class CandidatesIndexViewModel
{
    public IReadOnlyList<CandidateSummary> Candidates { get; set; } = Array.Empty<CandidateSummary>();
    public IReadOnlyList<JobSummary> Jobs { get; set; } = Array.Empty<JobSummary>();
    public int HighMatchCount { get; set; }
    public int ShortlistedCount { get; set; }
    public int AverageMatchScore { get; set; }
}
