using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using proje.Models;

namespace proje.Controllers;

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
    
     public IActionResult iletisim()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }



    public IActionResult Projects()
    {
        return View();
    }

    public IActionResult ProjectDetail(string id)
    {
        // In a real application, you would fetch project data based on the id
        ViewBag.ProjectId = id;
        return View();
    }



    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Contact(string name, string email, string subject, string message)
    {
        // Gerçek uygulamada burada email gönderme işlemi yapılabilir
        ViewBag.Success = "Mesajınız başarıyla gönderildi! En kısa sürede size dönüş yapacağım.";
        return View();
    }


    
   


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
