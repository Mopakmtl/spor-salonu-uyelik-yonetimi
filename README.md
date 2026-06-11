# 💪 Spor Salonu Üyelik Yönetimi

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core_9.0.15-512BD4?style=for-the-badge&logo=entity-framework&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap_5.3.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-0769AD?style=for-the-badge&logo=jquery&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

---

## 📋 Proje Adı ve Açıklaması

**Spor Salonu Üyelik Yönetimi**, fitness ve spor salonlarının üye kayıt süreçlerini dijital ortama taşıyan, paket bazlı üyelik yönetimi sunan web tabanlı bir uygulamadır. Bu sistem sayesinde salon yöneticileri üyelerini kolayca kaydedebilir, üyelik sürelerini takip edebilir ve farklı paket seçenekleri sunarak abonelik gelirlerini yönetebilir.

**Amaç:** Spor salonu üyelik süreçlerini otomatize ederek operasyonel yükü azaltmak, üye sadakatini artırmak ve süre bazlı uyarılarla yenileme oranlarını yükseltmektir.

**Kimler için:** Spor salonu işletmecileri, fitness merkezi yöneticileri, kişisel antrenörler ve resepsiyon görevlileri.

---

## ✨ Özellikler

- ✅ **Kullanıcı Yönetimi** – Kayıt, giriş, çıkış işlemleri (Session tabanlı)
- ✅ **Paket Yönetimi** – Üyelik paketleri oluşturma, düzenleme, silme
- ✅ **Üye Kayıt** – Yeni üye ekleme, seçilen pakete göre otomatik bitiş tarihi hesaplama
- ✅ **Üye Listesi** – Tüm üyeleri paket ve kaydeden kullanıcı bilgisiyle listeleme
- ✅ **Üye Detay** – Üye bilgilerini, paketini ve üyelik süresini görüntüleme
- ✅ **Dashboard Paneli** – Toplam üye, aktif üye, süresi yaklaşan üyeler, paket sayısı
- ✅ **Aktif Üye Takibi** – Bitiş tarihine göre otomatik "Aktif / Yakında Bitecek / Süresi Doldu" etiketleme
- ✅ **30 Gün Uyarısı** – Süresi 30 gün içinde dolacak üyeler için ön uyarı
- ✅ **Son 10 Üye** – En son kaydedilen üyelerin anlık görünümü
- ✅ **Koyu Tema (Dark Theme)** – Spor salonuna özel modern ve enerjik koyu tema

---

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Sürüm | Açıklama |
|-----------|-------|----------|
| **ASP.NET Core MVC** | 9.0 | Web uygulama çatısı |
| **Entity Framework Core** | 9.0.15 | ORM – Veritabanı işlemleri |
| **MySQL** | 8.0+ | Veritabanı yönetim sistemi |
| **MySql.EntityFrameworkCore** | 9.0.15 | MySQL veritabanı sağlayıcısı |
| **Bootstrap** | 5.3.3 | Önyüz tasarım kütüphanesi |
| **Bootstrap Icons** | 1.11.3 | İkon kütüphanesi |
| **jQuery** | 3.x | JavaScript kütüphanesi |
| **Session Yönetimi** | — | Kullanıcı oturumları |

---

## 🗄 Veritabanı Şeması (ERD)

### Tablo: `Kullanicilar`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `AdSoyad` | nvarchar | Kullanıcının adı soyadı |
| `Email` | nvarchar | E-posta adresi (benzersiz) |
| `Sifre` | nvarchar | Şifre |
| `KayitTarihi` | datetime | Kayıt tarihi |

### Tablo: `Paketler`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `Ad` | nvarchar | Paket adı (Örn: "Standart", "Premium") |
| `Fiyat` | decimal(18,2) | Paket ücreti |
| `AySuresi` | int | Paket süresi (ay cinsinden) |

### Tablo: `Uyeler`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `AdSoyad` | nvarchar | Üye adı soyadı |
| `Eposta` | nvarchar | Üye e-posta adresi |
| `Telefon` | nvarchar | Üye telefon numarası |
| `BaslangicTarihi` | datetime | Üyeliğin başlangıç tarihi |
| `BitisTarihi` | datetime | Üyeliğin bitiş tarihi (otomatik hesaplanır) |
| `PaketId` | int (FK → Paketler.Id) | Seçilen paket referansı |
| `KullaniciId` | int (FK → Kullanicilar.Id) | Kaydı yapan kullanıcı referansı |
| `KayitTarihi` | datetime | Sistem kayıt tarihi |

### İlişkiler

```
Kullanicilar 1 ── * Uyeler (kaydı yapan kullanıcı)
Paketler     1 ── * Uyeler (seçilen paket)
Uyeler       * ── 1 Kullanicilar
Uyeler       * ── 1 Paketler
```

---

## 🚀 Kurulum Adımları

### 1. Projeyi Clone'la

```bash
git clone https://github.com/Mopakmtl/spor-salonu-uyelik-yonetimi.git
cd spor-salonu-uyelik-yonetimi
```

### 2. MySQL'de Veritabanı Oluştur

```sql
CREATE DATABASE SporSalonuDb;
```

### 3. Connection String'i Güncelle

`appsettings.json` dosyasını açın:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SporSalonuDb;User=root;Password=sifreniz;"
  }
}
```

### 4. Migration'ları Çalıştır

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Projeyi Çalıştır

```bash
dotnet run
```

---

## 📁 Proje Yapısı

```
SporSalonu/
│
├── Controllers/
│   ├── HomeController.cs         # Dashboard paneli
│   ├── KullaniciController.cs    # Kayıt, giriş, çıkış
│   ├── PaketController.cs        # Paket CRUD işlemleri
│   └── UyeController.cs          # Üye CRUD işlemleri
│
├── Data/
│   └── AppDbContext.cs           # DbContext – ilişki tanımları
│
├── Models/
│   ├── ErrorViewModel.cs
│   ├── Kullanici.cs
│   ├── Paket.cs
│   └── Uye.cs
│
├── Views/
│   ├── Home/                     # Panel, Privacy
│   ├── Kullanici/                # Login, Register
│   ├── Paket/                    # Paket listeleme, ekleme, düzenleme
│   ├── Shared/                   # Layout, Error, Validation
│   ├── Uye/                      # Üye listeleme, ekleme, düzenleme, detay
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
├── SporSalonu.csproj
└── SporSalonu.sln
```

---

## 🌐 API / Controller Endpoint'leri

| HTTP Metot | Route | Controller | Action | Açıklama |
|------------|-------|------------|--------|----------|
| GET | `/` | Home | Index | Dashboard paneli |
| GET | `/Home/Privacy` | Home | Privacy | Gizlilik sayfası |
| GET | `/Home/Error` | Home | Error | Hata sayfası |
| GET | `/Kullanici/Register` | Kullanici | Register | Kayıt formu |
| POST | `/Kullanici/Register` | Kullanici | Register | Kullanıcı kaydı |
| GET | `/Kullanici/Login` | Kullanici | Login | Giriş formu |
| POST | `/Kullanici/Login` | Kullanici | Login | Kullanıcı girişi |
| GET | `/Kullanici/Logout` | Kullanici | Logout | Oturum kapatma |
| GET | `/Paket` | Paket | Index | Tüm paketleri listele |
| GET | `/Paket/Create` | Paket | Create | Yeni paket formu |
| POST | `/Paket/Create` | Paket | Create | Paket kaydet |
| GET | `/Paket/Edit/{id}` | Paket | Edit | Paket düzenleme formu |
| POST | `/Paket/Edit` | Paket | Edit | Paket güncelle |
| GET | `/Paket/Delete/{id}` | Paket | Delete | Paket sil |
| GET | `/Uye` | Uye | Index | Tüm üyeleri listele |
| GET | `/Uye/Create` | Uye | Create | Yeni üye kayıt formu |
| POST | `/Uye/Create` | Uye | Create | Üye kaydet |
| GET | `/Uye/Edit/{id}` | Uye | Edit | Üye düzenleme formu |
| POST | `/Uye/Edit` | Uye | Edit | Üye güncelle |
| GET | `/Uye/Delete/{id}` | Uye | Delete | Üye sil |
| GET | `/Uye/Details/{id}` | Uye | Details | Üye detayı |

---

## ⚙ İş Mantığı

### Üyelik Kayıt Süreci
1. Kullanıcı sisteme giriş yapar (giriş yapmamışsa login sayfasına yönlendirilir).
2. `UyeController.Create` sayfasında üye bilgileri (ad soyad, e-posta, telefon) ve başlangıç tarihi girilir.
3. Kullanıcı bir paket seçer (örneğin 3 aylık Premium paket).
4. Sistem, başlangıç tarihine paketin `AySuresi` kadar ay ekleyerek **bitiş tarihini otomatik hesaplar**.
5. Kaydı yapan kullanıcının ID'si (`KullaniciId`) session'dan alınarak kaydedilir.

### Üyelik Durumu Hesaplama
- **Aktif:** `BitisTarihi >= bugün`
- **Yakında Bitecek:** `BitisTarihi >= bugün` ve `BitisTarihi <= bugün + 30 gün`
- **Süresi Doldu:** `BitisTarihi < bugün`

Bu hesaplama hem Dashboard'da hem de üye listesinde görsel badge'ler ile gösterilir.

### Dashboard İstatistikleri
- **Toplam Üye:** `Uyeler.Count()`
- **Aktif Üye:** `Uyeler.Count(u => u.BitisTarihi >= DateTime.Now)`
- **Süresi Yaklaşan:** `Uyeler.Count(u => u.BitisTarihi >= now && u.BitisTarihi <= now + 30 gün)`
- **Paket Sayısı:** `Paketler.Count()`
- **Son Kayıtlar:** Son 10 üye (kayıt tarihine göre azalan sıralı)

---

## 📸 Ekran Görüntüleri

> *Ekran görüntüleri yakında eklenecektir.*

### Dashboard Paneli
```
[Toplam Üye: 45] [Aktif Üye: 38] [Süresi Yaklaşan: 7] [Paket Sayısı: 4]
────────────────────────────────────────────────────────────────────────
│ Son Kayıt Olan Üyeler                                              │
│ ────────────────────────────────────────────────────────────────────│
│ Ali Yılmaz   | ali@mail.com  | 01.06.2026 | 01.09.2026 | ✅ Aktif  │
│ Ayşe Demir   | ayse@mail.com | 15.05.2026 | 15.08.2026 | ✅ Aktif  │
│ Mehmet Can   | mehmet@mail.c | 01.04.2026 | 01.07.2026 | ⚠️ Yakında │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 📄 Lisans

Bu proje **MIT Lisansı** ile lisanslanmıştır. Detaylı bilgi için `LICENSE` dosyasına bakınız.

---

<p align="center">⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!</p>
