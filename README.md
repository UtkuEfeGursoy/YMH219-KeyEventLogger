# YMH 219 — KeyMatrix Telemetry (Eğitsel Key Event Logger)

## Proje Adı ve Kısa Açıklama
**YMH219-KeyEventLogger**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, yalnızca kendi penceresi odaktayken `KeyDown`, `KeyPress` ve `KeyUp` olaylarını izleyen eğitsel bir klavye olay telemetri uygulamasıdır. **v3.0 KeyMatrix Mimarisi** güncellemesiyle yatay üst bar kaldırılmış; sol koyu komut/telemetri rayı ve sağ canlı olay akışından oluşan iki bölmeli koyu terminal düzenine geçilmiştir.

## Güvenlik ve Kapsam Sınırı
Bu proje gerçek bir sistem keylogger'ı **değildir**:
- Global keyboard hook (`SetWindowsHookEx` vb.) kullanmaz.
- Arka planda/gizli çalışmaz, sistem başlangıcına eklenmez ve ağ üzerinden veri göndermez.
- Yalnızca kendi formu aktifken yapılan tuş girişlerini yerel olarak gösterir ve `.txt` dosyasına aktarır.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Özel GDI+ `MatrixControls` (`MatrixButton`, `MatrixKpiTile`, `MatrixTextInput`)
- **Dosya İşlemleri:** `System.IO.StreamWriter`
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project YMH219-KeyEventLogger/YMH219-KeyEventLogger.csproj
```

## Uygulamanın Temel Özellikleri
- **Odak Kontrollü Tuş İzleme:** Sol rayda `Başlat` / `Durdur` / `Temizle`, `.txt Dışa Aktar` ve `KeyPress`/`KeyUp` filtre anahtarları.
- **Zaman & Olay Türü Filtreleme:** Sağ üst test ve filtre şeridinden tarih/saat aralığına ek olarak olay türüne (`Tüm Olaylar`, `KeyDown`, `KeyPress`, `KeyUp`) göre filtreleme.
- **Canlı İstatistikler & Neon Frekans Çubukları:** `Toplam Olay`, `KeyDown Sayısı`, `En Sık Tuş` kutucukları ve Camgöbeği (`#06B6D4`) yatay frekans analizi.
- **.txt Dışa Aktarma:** Kayıtları `StreamWriter` ile sekme-ayrımlı `.txt` raporuna aktarma.

## Tasarım Mimarisi ve Metrikleri (Dark Cyber Matrix Split-Terminal)
- **Yatay Üst Barsız İki Sütunlu Terminal:**
  1. **Sol Komut ve Telemetri Rayı (`310px`, `#111827`):** Marka bloğu, canlı kayıt durum rozeti (`KAYIT AKTİF` / `KAYIT DURDURULDU`), kontrol butonları, KPI kutuları ve frekans listesi.
  2. **Sağ Olay Akış Matrisi (`#0B0F19`):** Mekanik tuş rozetleri (`Keycap`), `KeyDown` (`#06B6D4` Camgöbeği), `KeyPress` (`#8B5CF6` Menekşe), `KeyUp` (`#F59E0B` Kehribar) kapsülleri ve altta tek satırlık güvenlik kapsam bildirimi.
- **Odak Güvenliği:** Tüm kontrol butonlarında `TabStop = false` ayarlıdır; böylece kayıt sırasında `Space` veya `Enter` tuşları butonları tetiklemez.

## Son Güncelleme — Neler Değişti (v3.0)?
- **Yatay Üst Bar Kaldırıldı:** Koyu Siber Matris (`MatrixControls.cs`) sol komut rayı + sağ terminal düzeni sıfırdan tasarlandı.
- **Türkçe Karakter ve E2E Doğrulama:** `tr-TR` kültürüne uygun büyük harf (`İ`/`I`) KPI başlıkları düzeltildi; kayıt başlatma, olay biriktirme, en sık tuş sıralaması, tarih/tür filtreleme ve `.txt` dışa aktarma uçtan uca test edildi.

## Ekran Görüntüleri

### Başlangıç (Kayıt Durduruldu) — Koyu Siber Telemetri Rayı
![Başlangıç Ekranı](docs/screenshot-1.png)

### Aktif Kayıt, Mekanik Keycap Rozetleri ve Frekans Çubukları
![Aktif Kayıt Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Güvenlik sınırları gereği uygulama odağını kaybettiğinde tuş olaylarını yakalamaz.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
