# YMH219-KeyEventLogger

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi için geliştirilen **eğitsel bir Key Event Logger** (klavye olayı kaydedici). Uygulama, kendi penceresi aktifken basılan tuşların adını ve zamanını bir listede gösterir; kullanıcı isterse bu kayıtları bir `.txt` dosyasına kaydeder.

Projenin amacı; Windows Forms'ta `KeyDown` / `KeyUp` olaylarının nasıl yakalandığını, olay bilgisinin (tuş, yardımcı tuşlar, zaman) nasıl işlendiğini, dosya işlemlerini (`StreamWriter`) ve hata yönetimini nesne tabanlı bir yapı içinde göstermektir.

> **Güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı **değildir**. Tuşlar yalnızca uygulamanın kendi penceresi odaktayken formun kendi olaylarından okunur. Global keyboard hook, gizli/arka plan çalışma, başlangıçta otomatik açılma, parola toplama, başka uygulamalardan veri alma veya ağ üzerinden gönderme **yoktur**. Pencere odağı kaybettiğinde ekranda bu durum ayrıca belirtilir.

## Kullanılan Teknolojiler

- C#
- .NET Framework 4.8
- Windows Forms (`KeyDown`, `KeyUp`, `KeyPreview`, `ListBox`, `Timer`, `SaveFileDialog`)
- `System.IO` (`StreamWriter`) ile dosya işlemleri
- LINQ (en sık basılan tuşları sıralamak için)
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/ezgiefsa1/YMH219-KeyEventLogger.git
   ```
2. `YMH219-KeyEventLogger.sln` dosyasını Visual Studio ile açın.
3. Bilgisayarda **.NET Framework 4.8** kurulu olmalıdır (Windows 10/11'de varsayılan olarak bulunur).
4. Üst menüden **Başlat** düğmesine veya **F5** tuşuna basın.

## Kullanım

| Kontrol | İşlev |
|---------|-------|
| **▶ Başlat** | Kaydı başlatır, durum göstergesi kırmızı "KAYIT AÇIK" olur |
| **■ Durdur** | Kaydı durdurur, gösterge gri "KAYIT KAPALI" olur |
| **Temizle** | Onay aldıktan sonra ekrandaki kayıtları ve istatistiği siler |
| **Kaydet (.txt)** | Kayıtları kullanıcının seçtiği konuma `.txt` dosyası olarak yazar |
| **KeyUp olaylarını da göster** | İşaretlenirse tuş bırakma olayları da listeye eklenir |

Kayıt formatı:
```
[27.11.2026 18:31:05.123] KeyDown  Ctrl + S
[27.11.2026 18:31:05.240] KeyUp    S
[27.11.2026 18:31:06.010] KeyDown  A  (basılı tutuluyor)
```

## Temel Özellikler

- Pencere aktifken basılan tuşun adı ve milisaniyeli zaman bilgisi `ListBox` üzerinde gösterilir.
- `Ctrl`, `Alt`, `Shift` kombinasyonları birlikte yazılır (ör. `Ctrl + Shift + Z`).
- Basılı tutulan tuşun tekrar eden `KeyDown` olayları "(basılı tutuluyor)" olarak işaretlenir.
- Kayıt açıkken `Tab` ve ok tuşları da yakalanır (`ProcessDialogKey` geçersiz kılınarak).
- Kayıt durumunu gösteren renkli, yanıp sönen bir gösterge ve pencere başlığında "● KAYITTA" bilgisi vardır.
- Pencere odak dışındayken alt kısımda "başka programlardaki tuşlar kaydedilmez" uyarısı çıkar.
- `.txt` dosyasına kaydetme `try-catch` ile korunur; yetki yoksa veya dosya kullanımdaysa kullanıcıya anlaşılır bir mesaj gösterilir.
- **İsteğe bağlı geliştirme:** Toplam tuş sayısı ve en sık basılan 10 tuşun istatistiği anlık olarak gösterilir.

## Sınıf Tasarımı

| Sınıf | Görevi |
|-------|--------|
| `KeyRecord` | Tek bir klavye olayı: zaman, tuş, yardımcı tuşlar, olay türü (`KeyDown`/`KeyUp`), tekrar bilgisi ve kayıt formatı (`ToString`) |
| `KeyLogger` | Kaydı başlatma/durdurma, kayıt listesini tutma, basılı tuşları takip etme; `RecordAdded` ve `RecordingChanged` olaylarıyla formu bilgilendirme |
| `KeyStatistics` | Toplam basış sayısı ve tuş bazında sayaç (`Dictionary`), en sık basılan tuşları sıralama |
| `KeyNameHelper` | `Keys` değerlerini okunabilir isimlere çevirme (ör. `D5` → `5`, `Return` → `Enter`) |
| `LogFileWriter` | Kayıtları `StreamWriter` ile `.txt` dosyasına yazma ve hata yönetimi |
| `MainForm` | Arayüz, klavye olaylarını `KeyLogger`'a iletme, durum göstergesi ve istatistik güncelleme |

## Ekran Görüntüleri

**Kayıt açıkken**

![Kayıt açık](screenshots/kayit-acik.png)

**Kayıt durdurulmuş, istatistikler**

![Kayıt kapalı](screenshots/kayit-kapali.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Sadece tuş adı kaydedilir; klavye düzenine göre üretilen karakter (ör. `ç`, `ş`) ayrıca gösterilmez.
- Kayıtlar sadece kullanıcı **Kaydet** dediğinde dosyaya yazılır; uygulama kapatılınca kaydedilmemiş kayıtlar silinir.
- `PrintScreen` gibi Windows'un kendisinin işlediği bazı tuşlar formda `KeyDown` olayı üretmeyebilir.
- Tarih/saat aralığına göre filtreleme (isteğe bağlı madde) eklenmemiştir.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
