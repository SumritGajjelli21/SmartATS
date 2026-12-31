using Microsoft.AspNetCore.Mvc;

namespace SmartATS.Web.Controllers;

public class AccountController : Controller
{
    public IActionResult Login()
    {
        ViewData["Title"] = "Sign In (Phase 2 Preview)";
        ViewData["ActiveNav"] = "Login";
        return View();
    }

    public IActionResult Register()
    {
        ViewData["Title"] = "Create Account (Phase 2 Preview)";
        ViewData["ActiveNav"] = "Login";
        return View();
    }
}
