<div align="center">

# KeyMatrix Telemetry — Eğitsel Klavye Olay İzleyici (`YMH219-KeyEventLogger`)

**Yalnızca aktif pencere odaklı çalışan, mekanik tuş rozetli ve canlı frekans analizli koyu siber telemetri terminali.**

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![UI](https://img.shields.io/badge/UI-KeyMatrix%20Terminal-06B6D4?style=flat-square)](#tasarım-sistemi-ve-uiux-mimarisi)
[![Scope](https://img.shields.io/badge/Kapsam-Aktif%20Pencere%20İçi-10B981?style=flat-square)](#güvenlik-ve-kapsam-sınırı)

</div>

---

## Proje Adı ve Kısa Açıklama

**YMH219-KeyEventLogger (KeyMatrix Telemetry)**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında geliştirilmiş, `KeyDown`, `KeyPress` ve `KeyUp` olay yaşam döngüsünü gerçek zamanlı görselleştiren, tarih/tür filtreleme ve `.txt` raporlama sunan eğitsel bir Windows Forms uygulamasıdır.

> [!IMPORTANT]
> **Güvenlik ve Kapsam Sınırı:** Bu proje gerçek bir sistem keylogger'ı **değildir**. Global keyboard hook (`SetWindowsHookEx`) kullanmaz, arka planda çalışmaz, başlangıca eklenmez ve ağ üzerinden veri göndermez; yalnızca kendi penceresi odaktayken olay izler.

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Katman | Teknoloji / Bileşen | Rolü |
| :--- | :--- | :--- |
| **Hedef Çatı** | `.NET 8.0 (LTS)` (`net8.0-windows`) | Tüm ders/lab bilgisayarlarında sorunsuz Visual Studio 2022+ desteği |
| **Dil & Arayüz** | C# 12 + Windows Forms + `MatrixControls` | Sol komut rayı + sağ koyu olay matrisi GDI+ bileşenleri |
| **Dosya İşlemleri** | `System.IO.StreamWriter` | Filtrelenmiş veya tam olay listesinin sekme-ayrımlı `.txt` çıktısı |
| **Harici NuGet Paketi** | Yok | Saf .NET 8 event modeli (`KeyPreview = true`) |

---

## Kurulum ve Çalıştırma Adımları

### 1. Visual Studio 2022+ ile Çalıştırma
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-KeyEventLogger.git
```
1. `YMH219-KeyEventLogger.sln` çözüm dosyasını Visual Studio ile açın ve **`F5`** ile çalıştırın.

### 2. .NET CLI ile Çalıştırma
```bash
cd YMH219-KeyEventLogger
dotnet run --project YMH219-KeyEventLogger/YMH219-KeyEventLogger.csproj
```

---

## Uygulamanın Temel Özellikleri

- **Pencere İçi Olay Yakalama (`KeyLogManager`):** `Başlat` / `Durdur` / `Temizle` kontrolleri, renkli durum rozeti (`KAYIT AKTİF` / `KAYIT DURDURULDU`) ve seçilebilir `KeyPress`/`KeyUp` anahtarları.
- **Zaman & Olay Türü Filtresi:** Sağ üst şeritteki tarih-saat seçicileri ve olay türü (`Tüm Olaylar`, `KeyDown`, `KeyPress`, `KeyUp`) ile anlık kayıt süzme.
- **Canlı KPI & Frekans Analizi:** `TOPLAM OLAY`, `KEYDOWN SAYISI`, `EN SIK TUŞ` sayaçları ve sol rayda Camgöbeği neon yatay frekans çubukları.
- **Odak Güvenliği (`TabStop = false`):** Kayıt sırasında `Space` veya `Enter` tuşlarının yanlışlıkla buton tetiklemesini önleyen kontrol koruması.

---

## Tasarım Sistemi ve UI/UX Mimarisi

| Tasarım Boyutu | Uygulanan Karar |
| :--- | :--- |
| **Yerleşim Geometrisi** | Yatay üst barsız 2 bölmeli terminal: **Sol Komut/Telemetri Rayı** (`310px`) + **Sağ Olay Akış Matrisi** (`Esnek`) |
| **Renk Paleti** | Derin Matris `#0B0F19` · Obsidian Ray `#111827` · Camgöbeği (`KeyDown`) `#06B6D4` · Menekşe (`KeyPress`) `#8B5CF6` · Kehribar (`KeyUp`) `#F59E0B` |
| **Görsel Kodlama** | Zaman damgası (`Consolas`), olay türü kapsülü, mekanik tuş başlığı (`Keycap`) rozeti ve karakter detayı |

---

## Son Güncelleme — Neler Değişti (v3.0)?

- **Üst Bar Kaldırılarak Split-Terminal Kuruldu:** Önceki ortak başlık şeridi silindi; uygulamaya özgü koyu siber telemetri arayüzü (`MatrixControls.cs`) yazıldı.
- **Türkçe Kültür (`tr-TR`) & E2E Doğrulama:** KPI başlıklarındaki `I`/`İ` dönüşümü düzeltildi; kayıt, frekans sıralama, tarih/tür filtreleme ve `.txt` dışa aktarma uçtan uca doğrulandı.

---

## Ekran Görüntüleri

### 1. Başlangıç Durumu — Koyu Siber Komut Rayı ve Bekleme Modu
![Başlangıç Ekranı](docs/screenshot-1.png)

### 2. Aktif Kayıt — Mekanik `Keycap` Rozetleri ve Canlı Frekans Çubukları
![Aktif Kayıt Ekranı](docs/screenshot-2.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

- **Neden `.NET 8.0 (LTS)` Seçildi?** Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil güncel SDK'larla sorunsuz derlenir.
- Güvenlik sınırları gereği pencere odağını kaybettiğinde klavye girişlerini izlemez.

---

## Öğrenci Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
