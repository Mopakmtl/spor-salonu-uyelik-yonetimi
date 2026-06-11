using Microsoft.AspNetCore.Mvc;
using SporSalonu.Data;
using SporSalonu.Models;

namespace SporSalonu.Controllers;

public class PaketController : Controller
{
    private readonly AppDbContext _db;

    public PaketController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var paketler = _db.Paketler.ToList();
        return View(paketler);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Paket paket)
    {
        _db.Paketler.Add(paket);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var paket = _db.Paketler.Find(id);
        if (paket == null) return NotFound();
        return View(paket);
    }

    [HttpPost]
    public IActionResult Edit(Paket paket)
    {
        _db.Paketler.Update(paket);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var paket = _db.Paketler.Find(id);
        if (paket != null)
        {
            _db.Paketler.Remove(paket);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
