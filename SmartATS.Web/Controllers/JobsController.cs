using Microsoft.AspNetCore.Mvc;
using SmartATS.Web.Services;
using SmartATS.Web.ViewModels;

namespace SmartATS.Web.Controllers;

public class JobsController : Controller
{
    private readonly ISampleDataService _sampleData;

    public JobsController(ISampleDataService sampleData)
    {
        _sampleData = sampleData;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Job Postings";
        ViewData["ActiveNav"] = "Jobs";

        var jobs = _sampleData.GetJobs();

        var viewModel = new JobsIndexViewModel
        {
            Jobs = jobs,
            OpenCount = jobs.Count(j => j.Status == "Open"),
            DraftCount = jobs.Count(j => j.Status == "Draft"),
            TotalApplicants = jobs.Sum(j => j.ApplicantCount)
        };

        return View(viewModel);
    }
}
