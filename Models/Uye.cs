namespace SporSalonu.Models;

public class Uye
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public string Eposta { get; set; }
    public string Telefon { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public int PaketId { get; set; }
    public int KullaniciId { get; set; }
    public DateTime KayitTarihi { get; set; }

    public Paket Paket { get; set; }
    public Kullanici Kullanici { get; set; }
}
