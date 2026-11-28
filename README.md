# YMH 219 — Key Event Logger (Eğitsel Klavye Olay İzleyici)

## Proje Adı ve Kısa Açıklama
**YMH219-KeyEventLogger**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, Apple Console / Activity Monitor tasarım mimarisine sahip eğitsel bir klavye olay izleme uygulamasıdır. Uygulama yalnızca kendi penceresi odaktayken gerçekleşen `KeyDown`, `KeyPress` ve `KeyUp` olaylarını yakalar.

## Güvenlik ve Kapsam Sınırı
Bu proje gerçek bir sistem keylogger'ı **değildir**:
- Global keyboard hook (`SetWindowsHookEx` vb.) kullanmaz.
- Arka planda/gizli çalışmaz, sistem başlangıcına eklenmez ve ağ üzerinden hiçbir veri göndermez.
- Yalnızca kendi formu aktif/odaklı iken yapılan tuş girişlerini yerel olarak listeler ve kullanıcının isteğiyle `.txt` dosyasına aktarır.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Apple HIG özel çizimli GDI+ kontrolleri (`AppleButton`, `AppleCardPanel`, `AppleStatusBadge`)
- **Dosya İşlemleri:** `System.IO.StreamWriter`
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-KeyEventLogger.git
   ```
2. `YMH219-KeyEventLogger.sln` dosyasını Visual Studio 2022+ ile açın ve `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-KeyEventLogger
dotnet run --project YMH219-KeyEventLogger/YMH219-KeyEventLogger.csproj
```

## Uygulamanın Temel Özellikleri
- **Başlat / Durdur / Temizle:** Kayıt durumunu kontrol eden butonlar ve üstte canlı yeşil/kırmızı durum rozeti (`AppleStatusBadge`).
- **Zaman Damgalı Olay Listesi:** Yakalanan tuş adı, olay türü (`KeyDown`, `KeyPress`, `KeyUp`), karakter ve değiştirici tuşlar milisaniye düzeyinde gösterilir.
- **.txt Dışa Aktarma:** Kayıtlar `StreamWriter` ile düzenli sekme-ayrımlı `.txt` dosyası olarak dışa aktarılabilir.
- **Ek Geliştirmeler:**
  - Toplam olay, `KeyDown` sayısı ve en sık basılan tuş istatistikleri
  - Tarih/saat aralığına göre kayıt filtreleme (`DateTimePicker`)

## Ekran Görüntüleri

### Başlangıç (Kayıt Durduruldu) Görünümü
![Başlangıç Ekranı](docs/screenshot-1.png)

### Aktif Kayıt, Yakalanan Tuş Olayları ve İstatistikler
![Aktif Kayıt Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Güvenlik kuralları gereği uygulama odağını kaybettiğinde tuş yakalamaz; başka pencerelerdeki girişleri izlemez.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
