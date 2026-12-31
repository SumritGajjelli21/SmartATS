using SmartATS.Web.Models;

namespace SmartATS.Web.ViewModels;

public class JobsIndexViewModel
{
    public IReadOnlyList<JobSummary> Jobs { get; set; } = Array.Empty<JobSummary>();
    public int OpenCount { get; set; }
    public int DraftCount { get; set; }
    public int TotalApplicants { get; set; }
}
