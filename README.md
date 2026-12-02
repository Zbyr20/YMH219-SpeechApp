# YMH219 – Speech-to-Text ve Text-to-Speech Uygulaması

Ses ve metin arasında **çift yönlü dönüşüm** yapan Windows Forms uygulaması:

- **Text-to-Speech:** yazılan metni sesli okur (ses seçimi, hız, ses düzeyi, okunan kelimeyi vurgulama, `.wav` kaydı).
- **Speech-to-Text:** mikrofondan alınan konuşmayı metne çevirir; **iki farklı tanıma motoru** arasında seçim yapılabilir.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows10.0.19041.0` (Windows 10/11 API'leri için) |
| **System.Speech** (NuGet `8.0.0`) | `SpeechSynthesizer` (TTS) ve `SpeechRecognitionEngine` (çevrimdışı STT, SAPI) |
| **Windows.Media.SpeechRecognition** (WinRT) | Windows'un yerleşik tanıyıcısı – **Türkçe dahil** yüklü dilleri destekler |
| Windows Forms | RichTextBox, TrackBar, ComboBox, ProgressBar, StatusStrip |

## Kurulum ve Çalıştırma

1. Visual Studio 2022 + .NET 8 SDK (Windows 10 1809 veya üzeri).
2. `YMH219-SpeechApp.sln` → **F5**. NuGet paketi (`System.Speech`) ilk derlemede otomatik indirilir.

### Türkçe konuşma tanıma için

- **Motor:** "Windows (WinRT, Türkçe destekli)" → **Dil:** `tr-TR`
- Windows **Ayarlar → Zaman ve dil → Konuşma** bölümünde Türkçe konuşma paketi yüklü olmalı.
- **Ayarlar → Gizlilik ve güvenlik → Konuşma → Çevrimiçi konuşma tanıma: Açık** (serbest dikte için gerekli).
- **Ayarlar → Gizlilik ve güvenlik → Mikrofon → Masaüstü uygulamalarının mikrofona erişmesine izin ver: Açık**.

"System.Speech (SAPI)" motoru tamamen çevrimdışıdır ama Windows'ta genelde yalnızca İngilizce tanıyıcı bulunur (`en-US`).

## Temel Özellikler

**Text-to-Speech**
- TextBox/RichTextBox içindeki metni okuma: **▶ Oku**, **⏸ Duraklat / ▶ Devam**, **■ Durdur**, **Temizle**.
- Okunan kelime metin üzerinde **sarı ile vurgulanır** (`SpeakProgress` olayı).
- `.txt` dosyasından metin yükleme — kodlama otomatik algılanır: UTF-8 (BOM'lu/BOM'suz), UTF-16, UTF-32 ve eski Not Defteri'nin **ANSI (Windows-1254)** biçimi. Böylece ç, ğ, ı, İ, ö, ş, ü harfleri bozulmaz. 2 MB'tan büyük ya da metin olmayan dosyalar anlaşılır bir mesajla reddedilir.

**Speech-to-Text**
- **🎤 Dinlemeyi Başlat / ■ Durdur / Temizle**.
- Tanınan cümleler metin alanına eklenir; konuşma sürerken ara tahmin (italik) gösterilir.
- SAPI motorunda mikrofon **ses seviyesi çubuğu**.
- Mikrofon yok, izin verilmemiş, dil paketi yüklü değil gibi durumlarda **anlaşılır hata mesajı** (Ayarlar'da nereye bakılacağıyla birlikte).

**Arayüz geri bildirimi**
- Her bölümde renkli durum etiketi (Hazır / OKUNUYOR / DURAKLATILDI / DİNLENİYOR).
- Alt çubukta **"Aktif işlem: …"** göstergesi.

### İsteğe bağlı geliştirmeler (yapıldı)

- ✅ **Ses hızı ve ses seçimi** (+ ses düzeyi).
- ✅ **Dönüştürülen metni .txt dosyasına kaydetme.**
- ✅ **Konuşma tanıma sonuçlarını zaman damgası ve güven yüzdesiyle listeleme.**
- ➕ Okunan metni `.wav` dosyasına kaydetme, tanınan metni okuma alanına aktarma.

## Sınıf Yapısı

```
TextToSpeechService                 → SpeechSynthesizer sarmalayıcı: Speak, Pause, Resume, Stop,
                                      Rate, Volume, GetVoices, SelectVoice, SaveToWave
                                      olaylar: StateChanged, WordSpoken, SpeakCompleted
ISpeechToTextService (interface)    → StartAsync, StopAsync, GetLanguages, IsListening
                                      olaylar: TextRecognized, HypothesisChanged, ListeningStopped, AudioLevelChanged
 ├── SystemSpeechRecognitionService  → System.Speech (SAPI), çevrimdışı dikte
 └── WindowsSpeechRecognitionService → Windows.Media.SpeechRecognition (WinRT), sürekli tanıma
RecognitionResultInfo               → Time, Text, Confidence
SpeechServiceException              → kullanıcıya gösterilecek hata mesajları
TextFileDecoder (static)            → .txt okuma: BOM → katı UTF-8 → Windows-1254; boyut ve ikili dosya denetimi
MainForm                            → arayüz; motorlarla yalnızca arayüz (interface) üzerinden konuşur
```

Form hangi tanıma motorunun seçildiğini bilmez; `ISpeechToTextService` arayüzü üzerinden çalışır (**polimorfizm**). Yeni bir motor (ör. Azure Speech) eklemek için yalnızca bu arayüzü uygulayan bir sınıf yazmak yeterlidir.

## Testler

`SpeechApp.Tests` NuGet paketi kullanmayan küçük bir konsol projesidir. Uygulamanın Windows'a bağımlı olmayan dosyalarını (`TextFileDecoder`, `SpeechServiceException`) bağlantı olarak derler; bu yüzden Windows olmadan da çalışır.

```
dotnet run --project SpeechApp.Tests
```

Tüm testler geçerse çıkış kodu `0`'dır (`19 passed, 0 failed`).

## Ekran Görüntüleri

| Text-to-Speech | Speech-to-Text |
|---|---|
| ![TTS](screenshots/ekran1.png) | ![STT](screenshots/ekran2.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Türkçe **TTS sesi** (ör. "Microsoft Tolga") Windows'ta çoğunlukla yalnızca modern (OneCore) ses olarak gelir ve `System.Speech` listesinde görünmeyebilir; bu durumda listedeki diğer sesler kullanılır.
- WinRT motorunda serbest dikte, Windows'un çevrimiçi konuşma hizmetini kullanır (internet gerekir).
- Konuşma tanıma doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.
- Windows 11'in yeni sürümlerinde eski SAPI masaüstü tanıyıcıları kaldırılmıştır; konuşma dil paketi yüklü değilse iki motor da dil listesi boş gelir ve uygulama bunu kırmızı uyarıyla bildirir (ekran görüntülerinde bu durum görülmektedir). Türkçe tanıma için **Ayarlar → Zaman ve dil → Konuşma** bölümünden Türkçe konuşma paketini yükleyin.

## Öğrenci

- **Ad Soyad:** Zübeyir Aslan
- **Öğrenci No:** 240541099
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
