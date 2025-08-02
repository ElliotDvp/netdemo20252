using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using netdemo.Models;

namespace netdemo.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Registrar(string nombre, int edad, string frecuencia, int anios)
        {
            
            ViewData["Mensaje"] = $"GRACIAS {nombre} POR HABERTE REGISTRADO A NUESTRO JUEGO DE LOL";
            return View("Index");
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
