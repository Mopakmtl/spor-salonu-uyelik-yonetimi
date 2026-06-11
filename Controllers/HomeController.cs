using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SporSalonu.Models;
using SporSalonu.Data;

namespace SporSalonu.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _db;

    public HomeController(ILogger<HomeController> logger, AppDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public IActionResult Index()
    {
        ViewBag.TotalMembers = _db.Uyeler.Count();
        ViewBag.ActiveMembers = _db.Uyeler.Count(u => u.BitisTarihi >= DateTime.Now);
        ViewBag.ExpiringSoon = _db.Uyeler.Count(u => u.BitisTarihi >= DateTime.Now && u.BitisTarihi <= DateTime.Now.AddDays(30));
        ViewBag.TotalPackages = _db.Paketler.Count();
        ViewBag.RecentMembers = _db.Uyeler.OrderByDescending(u => u.KayitTarihi).Take(10).ToList();
        return View();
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
