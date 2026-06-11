using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SporSalonu.Data;
using SporSalonu.Models;

namespace SporSalonu.Controllers;

public class UyeController : Controller
{
    private readonly AppDbContext _db;

    public UyeController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var uyeler = _db.Uyeler.Include(u => u.Paket).Include(u => u.Kullanici).OrderByDescending(u => u.KayitTarihi).ToList();
        return View(uyeler);
    }

    public IActionResult Create()
    {
        ViewBag.Paketler = _db.Paketler.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(string adSoyad, string eposta, string telefon, DateTime baslangicTarihi, int paketId)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Kullanici");

        var paket = _db.Paketler.Find(paketId);
        if (paket == null) return NotFound();

        var uye = new Uye
        {
            AdSoyad = adSoyad,
            Eposta = eposta,
            Telefon = telefon,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = baslangicTarihi.AddMonths(paket.AySuresi),
            PaketId = paketId,
            KullaniciId = userId.Value,
            KayitTarihi = DateTime.Now
        };
        _db.Uyeler.Add(uye);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var uye = _db.Uyeler.Find(id);
        if (uye == null) return NotFound();
        ViewBag.Paketler = _db.Paketler.ToList();
        return View(uye);
    }

    [HttpPost]
    public IActionResult Edit(Uye uye)
    {
        _db.Uyeler.Update(uye);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var uye = _db.Uyeler.Find(id);
        if (uye != null)
        {
            _db.Uyeler.Remove(uye);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var uye = _db.Uyeler.Include(u => u.Paket).Include(u => u.Kullanici).FirstOrDefault(u => u.Id == id);
        if (uye == null) return NotFound();
        return View(uye);
    }
}
