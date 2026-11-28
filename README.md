# YMH219-KeyEventLogger — Key Event Logger (Eğitsel)

## Proje Adı ve Kısa Açıklama
**YMH219-KeyEventLogger**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş; **yalnızca kendi penceresi odaktayken** `KeyDown`, `KeyPress` ve `KeyUp` klavye olaylarını yakalayan, filtreleyen ve `.txt` olarak dışa aktarabilen eğitsel bir masaüstü uygulamasıdır.

> **Güvenlik ve Kapsam Sınırı:** Bu proje gerçek bir sistem keylogger'ı değildir. Global keyboard hook (`SetWindowsHookEx`) kullanmaz, arka planda/gizli çalışmaz, sistem başlangıcına eklenmez ve ağ üzerinden veri göndermez.

## Sınıf ve Mimari Yapı (OOP)
| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `KeyEventRecord` | `Models/KeyEventRecord.cs` | Olay zamanı, türü (`KeyDown`/`KeyPress`/`KeyUp`), tuş adı, karakter ve değiştirici tuşlar |
| `KeyLogManager` | `Services/KeyLogManager.cs` | Kayıt durumu, olay koleksiyonu, tarih/tür filtreleme, sık tuş analizi ve `.txt` aktarımı |
| `MatrixControls` | `UI/MatrixControls.cs` | Sol komut rayı ve olay listesi için özel kontroller (`MatrixButton`, `MatrixKpiTile`, `MatrixTextInput`) |
| `MainForm` | `MainForm.cs` | `KeyPreview` üzerinden pencere içi olay yakalama ve arayüz güncellemeleri |

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms)
- **Dosya İşlemleri:** `System.IO.StreamWriter`
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.sln` dosyasını açın ve `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-KeyEventLogger
dotnet run --project YMH219-KeyEventLogger/YMH219-KeyEventLogger.csproj
```

## Uygulamanın Temel Özellikleri
- **Kayıt Kontrolü:** `Başlat`, `Durdur`, `Temizle` butonları ve güncel durumu gösteren aktif/pasif durum göstergesi.
- **Pencere İçi Olay Yakalama:** `KeyPreview = true` ile yalnızca uygulama penceresi aktifken basılan tuşlar zaman damgasıyla listelenir (`KeyPress` ve `KeyUp` yakalama seçenekleri açılıp kapatılabilir).
- **Tarih ve Tür Filtreleme:** Başlangıç/bitiş tarihi ve olay türüne (`Tüm Olaylar`, `KeyDown`, `KeyPress`, `KeyUp`) göre filtreleme.
- **İstatistik ve `.txt` Aktarımı:** Toplam olay sayısı, `KeyDown` sayısı, en sık basılan tuşlar frekans listesi ve `StreamWriter` ile `.txt` raporu kaydetme.

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Önceki ortak üst bar kaldırılarak **sol komut/istatistik rayı + sağ canlı olay listesi** şeklinde koyu iki bölmeli bir terminal düzeni oluşturuldu.
- Kayıt sırasında `Space` veya `Enter` tuşuna basıldığında butonların tetiklenmesini önlemek için tüm butonlarda `TabStop = false` kullanıldı.
- Türkçe büyük harf dönüşümü (`tr-TR`), kayıt/filtreleme/dışa aktarma senaryoları test edilerek doğrulandı.

## Ekran Görüntüleri

### Başlangıç Durumu (Kayıt Durduruldu)
![Başlangıç Ekranı](docs/screenshot-1.png)

### Aktif Kayıt, Olay Akışı ve Tuş Frekans Analizi
![Aktif Kayıt Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.
- Güvenlik gereksinimi gereği pencere odağını kaybettiğinde tuş girişlerini kaydetmez.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (`YMH 219`)
