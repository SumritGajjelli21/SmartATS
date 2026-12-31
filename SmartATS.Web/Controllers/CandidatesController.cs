using Microsoft.AspNetCore.Mvc;
using SmartATS.Web.Services;
using SmartATS.Web.ViewModels;

namespace SmartATS.Web.Controllers;

public class CandidatesController : Controller
{
    private readonly ISampleDataService _sampleData;

    public CandidatesController(ISampleDataService sampleData)
    {
        _sampleData = sampleData;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Candidates Directory";
        ViewData["ActiveNav"] = "Candidates";

        var candidates = _sampleData.GetCandidates();
        var jobs = _sampleData.GetJobs();

        var viewModel = new CandidatesIndexViewModel
        {
            Candidates = candidates.OrderByDescending(c => c.MatchScore).ToList(),
            Jobs = jobs,
            HighMatchCount = candidates.Count(c => c.MatchScore >= 85),
            ShortlistedCount = candidates.Count(c => c.Status == "Shortlisted" || c.Status == "Interview"),
            AverageMatchScore = candidates.Count > 0 ? (int)Math.Round(candidates.Average(c => c.MatchScore)) : 0
        };

        return View(viewModel);
    }
}
