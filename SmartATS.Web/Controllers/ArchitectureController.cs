using Microsoft.AspNetCore.Mvc;
using SmartATS.Web.Services;
using SmartATS.Web.ViewModels;

namespace SmartATS.Web.Controllers;

public class ArchitectureController : Controller
{
    private readonly ISampleDataService _sampleData;

    public ArchitectureController(ISampleDataService sampleData)
    {
        _sampleData = sampleData;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "System Architecture & Database Design";
        ViewData["ActiveNav"] = "Architecture";

        var viewModel = new ArchitectureViewModel
        {
            DatabaseTables = _sampleData.GetDatabaseTables(),
            Phases = _sampleData.GetDevelopmentPhases(),
            ProjectObjectives = _sampleData.GetProjectObjectives(),
            NonFunctionalRequirements = _sampleData.GetNonFunctionalRequirements()
        };

        return View(viewModel);
    }
}
