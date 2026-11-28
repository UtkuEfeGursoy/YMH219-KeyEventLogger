# YMH 219 — Key Event Telemetry (Eğitsel Key Event Logger)

## Proje Adı ve Kısa Açıklama
**YMH219-KeyEventLogger**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, yalnızca kendi penceresi odaktayken `KeyDown`, `KeyPress` ve `KeyUp` olaylarını izleyen eğitsel bir klavye olay izleme uygulamasıdır.

## Güvenlik ve Kapsam Sınırı
Bu proje gerçek bir sistem keylogger'ı **değildir**:
- Global keyboard hook (`SetWindowsHookEx` vb.) kullanmaz.
- Arka planda/gizli çalışmaz, sistem başlangıcına eklenmez ve ağ üzerinden veri göndermez.
- Yalnızca kendi formu aktifken yapılan tuş girişlerini yerel olarak gösterir ve `.txt` dosyasına aktarır.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Özel GDI+ `StudioControls`
- **Dosya İşlemleri:** `System.IO.StreamWriter`
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project YMH219-KeyEventLogger/YMH219-KeyEventLogger.csproj
```

## Uygulamanın Temel Özellikleri
- **Odak Kontrollü Tuş İzleme:** `Başlat` / `Durdur` / `Temizle` kontrolleri ve canlı kayıt durum rozeti.
- **Zaman & Olay Türü Filtreleme:** Tarih/saat aralığına ek olarak olay türüne (`Tüm Olaylar`, `KeyDown`, `KeyPress`, `KeyUp`) göre filtreleme.
- **Canlı İstatistikler:** `Toplam Olay`, `KeyDown Sayısı`, `En Sık Basılan Tuş` KPI kartları ve yatay frekans çubukları.
- **.txt Dışa Aktarma:** Kayıtları `StreamWriter` ile sekme-ayrımlı `.txt` raporuna aktarma.

## Tasarım Mimarisi ve Metrikleri (Studio Pro UI)
- **Izgara ve Boşluk Sistemi:** `18px` dış boşluk, 3'lü `68px` KPI şeridi, `14px` kart boşluğu, özel çizimli `34px` olay satırları.
- **Görsel Kodlama:** `KeyDown` (Kraliyet Mavisi `#2563EB`), `KeyPress` (Menekşe `#7C3AED`), `KeyUp` (Kehribar `#D97706`) rozetleri ve tuş başlığı (`Keycap`) kutucukları.

## Değişiklik Geçmişi / Neler Değişti (v2.0)
- **Odak Hatası Düzeltmesi:** Kayıt sırasında `Space` veya `Enter` tuşuna basıldığında butonların yanlışlıkla tetiklenmesini önlemek için tüm kontrol butonlarında `TabStop = false` uygulandı.
- **Yeni Filtre & Görselleştirme:** Olay türü filtresi (`cmbOlayTuru`), 3'lü KPI kartları, renkli `Keycap` olay satırları ve yatay frekans çubuklu istatistik paneli eklendi.

## Ekran Görüntüleri

### Başlangıç (Kayıt Durduruldu) Görünümü
![Başlangıç Ekranı](docs/screenshot-1.png)

### Aktif Kayıt, Renkli Olay Akışı ve Frekans Çubukları
![Aktif Kayıt Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Güvenlik sınırları gereği uygulama odağını kaybettiğinde tuş olaylarını yakalamaz.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
