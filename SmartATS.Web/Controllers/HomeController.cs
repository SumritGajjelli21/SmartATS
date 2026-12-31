using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartATS.Web.Models;
using SmartATS.Web.Services;

namespace SmartATS.Web.Controllers;

public class HomeController : Controller
{
    private readonly ISampleDataService _sampleData;

    public HomeController(ISampleDataService sampleData)
    {
        _sampleData = sampleData;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "SmartATS — AI-Powered Resume Screening & Applicant Tracking";
        ViewData["ActiveNav"] = "Home";

        var phases = _sampleData.GetDevelopmentPhases();
        return View(phases);
    }

    public IActionResult Privacy()
    {
        ViewData["Title"] = "Privacy & Data Policy";
        ViewData["ActiveNav"] = "";
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["Title"] = "Error";
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            Title = "Unexpected Error",
            Message = "An unexpected error occurred while handling your request. Please try again."
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatusError(int code)
    {
        var model = new ErrorViewModel
        {
            StatusCode = code,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            Title = code == 404 ? "Page Not Found" : $"HTTP {code}",
            Message = code == 404
                ? "The page you are looking for doesn't exist or may be scheduled for an upcoming development phase."
                : "The server could not complete your request."
        };

        ViewData["Title"] = model.Title;
        return View("Error", model);
    }
}
