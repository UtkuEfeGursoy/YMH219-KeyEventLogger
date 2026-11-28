<div align="center">

# KeyMatrix Telemetry — Key Event Logger

**Yalnızca Aktif Pencere Odaklı Eğitsel Klavye Olay İzleyici ve Frekans Analizi**

`YMH 219 · Nesne Tabanlı Programlama · Utku Efe Gürsoy (250542005)`

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square)](#)
[![NuGet](https://img.shields.io/badge/NuGet-Yok-64748B?style=flat-square)](#)

<br>

<img src="docs/screenshot-2.png" alt="KeyMatrix Aktif Kayıt Ekranı" width="820">

</div>

---

## Proje Adı ve Kısa Açıklama
**YMH219-KeyEventLogger**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş; **yalnızca kendi penceresi odaktayken** `KeyDown`, `KeyPress` ve `KeyUp` klavye olaylarını yakalayan, filtreleyen ve `.txt` olarak dışa aktarabilen eğitsel bir masaüstü uygulamasıdır.

> [!IMPORTANT]
> **Güvenlik ve Kapsam Sınırı:** Bu proje gerçek bir sistem keylogger'ı değildir. Global keyboard hook (`SetWindowsHookEx`) kullanmaz, arka planda/gizli çalışmaz, sistem başlangıcına eklenmez ve ağ üzerinden veri göndermez.

---

## Sınıf ve Mimari Yapı (OOP)

| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `KeyEventRecord` | `Models/KeyEventRecord.cs` | Olay zamanı, türü (`KeyDown`/`KeyPress`/`KeyUp`), tuş adı, karakter ve değiştirici tuşlar |
| `KeyLogManager` | `Services/KeyLogManager.cs` | Kayıt durumu, olay koleksiyonu, tarih/tür filtreleme, sık tuş analizi ve `.txt` aktarımı |
| `MatrixControls` | `UI/MatrixControls.cs` | Sol komut rayı ve olay listesi için özel kontroller (`MatrixButton`, `MatrixKpiTile`, `MatrixTextInput`) |
| `MainForm` | `MainForm.cs` | `KeyPreview` üzerinden pencere içi olay yakalama ve arayüz güncellemeleri |

```mermaid
classDiagram
    class MainForm
    class KeyLogManager {
        +Start()
        +Stop()
        +AddRecord()
        +FilterRecords()
        +ExportToTxt()
    }
    class KeyEventRecord {
        +Timestamp
        +EventType
        +KeyName
        +KeyChar
        +Modifiers
    }
    class MatrixControls

    MainForm --> KeyLogManager
    KeyLogManager "1" o-- "*" KeyEventRecord
    MainForm ..> MatrixControls
```

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Kullanım |
| :--- | :--- |
| **Dil ve Çatı** | C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms) |
| **Olay Modeli** | `Form.KeyPreview = true`, `KeyDown`, `KeyPress`, `KeyUp` |
| **Dosya İşlemleri** | `System.IO.StreamWriter` (sekme ayrımlı `.txt` raporu) |
| **Harici NuGet Paketi** | Yok |

---

## Kurulum ve Çalıştırma Adımları

### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.sln` dosyasını açın ve `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-KeyEventLogger
dotnet run --project YMH219-KeyEventLogger/YMH219-KeyEventLogger.csproj
```

---

## Uygulamanın Temel Özellikleri
- **Kayıt Kontrolü:** `Başlat`, `Durdur`, `Temizle` butonları ve güncel durumu gösteren aktif/pasif durum göstergesi.
- **Pencere İçi Olay Yakalama:** `KeyPreview = true` ile yalnızca uygulama penceresi aktifken basılan tuşlar zaman damgasıyla listelenir (`KeyPress` ve `KeyUp` seçenekleri açılıp kapatılabilir).
- **Tarih ve Tür Filtreleme:** Başlangıç/bitiş tarihi ve olay türüne (`Tüm Olaylar`, `KeyDown`, `KeyPress`, `KeyUp`) göre filtreleme.
- **İstatistik ve `.txt` Aktarımı:** Toplam olay sayısı, `KeyDown` sayısı, en sık basılan tuşlar frekans listesi ve `StreamWriter` ile `.txt` raporu kaydetme.

---

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Önceki ortak üst bar kaldırılarak **sol komut/istatistik rayı + sağ canlı olay listesi** şeklinde koyu iki bölmeli terminal düzeni oluşturuldu.
- Kayıt sırasında `Space` veya `Enter` tuşuna basıldığında butonların tetiklenmesini önlemek için tüm kontrol butonlarında `TabStop = false` uygulandı.

| Bölge | Renk | Açıklama |
| :--- | :--- | :--- |
| **Sol Komut Rayı** | `#111827` | Kayıt kontrol butonları, KPI kutuları ve frekans çubukları |
| **Sağ Olay Matrisi** | `#0B0F19` | Canlı olay akışı ve mekanik `Keycap` tuş rozetleri |
| **Olay Türü Vurguları** | `#06B6D4` / `#8B5CF6` / `#F59E0B` | `KeyDown` (Camgöbeği), `KeyPress` (Menekşe), `KeyUp` (Kehribar) |

---

## Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/screenshot-1.png" alt="Başlangıç Ekranı" width="420"><br><sub>Başlangıç Durumu (Kayıt Durduruldu)</sub></td>
    <td align="center"><img src="docs/screenshot-2.png" alt="Aktif Kayıt Ekranı" width="420"><br><sub>Aktif Kayıt, Olay Akışı ve Tuş Frekans Analizi</sub></td>
  </tr>
</table>

---

## Bilinen Sınırlamalar / Geliştirme Notları

> [!NOTE]
> Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan **`.NET 8.0`** hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.

- Güvenlik gereksinimi gereği pencere odağını kaybettiğinde tuş girişlerini kaydetmez.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
