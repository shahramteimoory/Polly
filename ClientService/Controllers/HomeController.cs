using ClientService.Models;
using ClientService.Models.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ClientService.Controllers;

public class HomeController(IApiService apiService, ILogger<HomeController> logger) : Controller
{

    public async Task<IActionResult> Index()
    {
        var result = await apiService.GetValues();
        return View(result);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
