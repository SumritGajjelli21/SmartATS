using Microsoft.AspNetCore.Mvc;
using SmartATS.Web.Services;
using SmartATS.Web.ViewModels;

namespace SmartATS.Web.Controllers;

public class DashboardController : Controller
{
    private readonly ISampleDataService _sampleData;

    public DashboardController(ISampleDataService sampleData)
    {
        _sampleData = sampleData;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Recruiter Dashboard";
        ViewData["ActiveNav"] = "Dashboard";

        var jobs = _sampleData.GetJobs();
        var candidates = _sampleData.GetCandidates();

        var viewModel = new DashboardViewModel
        {
            TotalApplicants = jobs.Sum(j => j.ApplicantCount),
            ActiveJobs = jobs.Count(j => j.Status == "Open"),
            ShortlistedCandidates = jobs.Sum(j => j.ShortlistedCount),
            AverageMatchScore = candidates.Count > 0 ? (int)Math.Round(candidates.Average(c => c.MatchScore)) : 0,
            PipelineStages = _sampleData.GetPipelineStages(),
            RecentCandidates = candidates.OrderByDescending(c => c.MatchScore).ToList(),
            ActiveJobList = jobs.Where(j => j.Status == "Open").Take(5).ToList(),
            RoadmapPhases = _sampleData.GetDevelopmentPhases()
        };

        return View(viewModel);
    }
}
