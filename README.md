# YMH219 — Speech Studio (Speech-to-Text & Text-to-Speech)

> **Nesne Tabanlı Programlama (YMH 219) · Ek Uygulama Ödevi #6**  
> Ses ve Metin Arasında Çift Yönlü Dönüşüm Yapan Windows Forms Masaüstü Uygulaması

---

## 👨‍🎓 Öğrenci Bilgileri

| Alan | Bilgi |
|---|---|
| **Adı Soyadı** | Gürkan Özkan |
| **Öğrenci Numarası** | 250542023 |
| **Bölüm** | Yazılım Mühendisliği |
| **Üniversite** | Fırat Üniversitesi |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **GitHub Kullanıcı Adı** | [@grknozkan](https://github.com/grknozkan) |
| **Repository Adı** | [YMH219-SpeechApp](https://github.com/grknozkan/YMH219-SpeechApp) |
| **Son Teslim Tarihi** | 30 Kasım 2026, 23:59 |

---

## 📌 Proje Amacı ve Açıklama

Bu proje, C# ve Windows Forms ortamında nesne yönelimli programlama (OOP) prensipleri, olay tabanlı mimari (event-driven architecture) ve asenkron işlem modelleri kullanılarak geliştirilmiş kapsamlı bir **Speech Studio** uygulamasıdır.

Uygulama ses ve metin arasında çift yönlü dönüşüm sağlar:
1. **Text-to-Speech (TTS):** Kullanıcının yazdığı veya dosyadan yüklediği metinleri Windows Speech Synthesis altyapısı ile sesli olarak okur.
2. **Speech-to-Text (STT):** Kullanıcının mikrofonundan alınan konuşmaları gerçek zamanlı olarak metne dönüştürür ve zaman damgalı olarak kaydeder.
3. **Donanım ve Hata Güvencesi:** Mikrofon bağlı olmaması veya sistemde SAPI konuşma tanıma paketi bulunmaması durumunda kullanıcıya anlaşılır hata ve yönlendirme mesajları verir; testi kolaylaştırmak adına dahili simülasyon desteği sunar.

---

## 📸 Ekran Görüntüleri

### 1. Text-to-Speech (Metinden Sese) Ekranı
Metin alanı, ses seçim listesi, hız/seviye ayar sürgüleri, anlık okuma göstergesi ve kontrol butonları:
![Text-to-Speech Ekranı](screenshots/01_tts_main.png)

### 2. Speech-to-Text (Sesten Metne) Ekranı
Mikrofon yönetimi, canlı konuşma algılama alanı, zaman damgalı tanıma geçmişi ve simülasyon test paneli:
![Speech-to-Text Ekranı](screenshots/01_stt_main.png)

### 3. Proje & Öğrenci Bilgisi Ekranı
Mimari tasarım, OOP katmanları, kullanılan teknolojiler ve öğrenci bilgileri:
![Hakkında Ekranı](<img width="961" height="653" alt="image" src="https://github.com/user-attachments/assets/ae9b298e-4197-47fb-8552-8ec6f1919362" />
)

---

## 🛠 Kullanılan Teknolojiler ve Kütüphaneler

| Teknoloji / Paket | Sürüm | Kullanım Amacı |
|---|---|---|
| **C# / .NET** | .NET 10.0-windows / C# 12 | Modern nesne yönelimli masaüstü uygulama çatısı |
| **Windows Forms** | .NET Windows Desktop | Grafiksel kullanıcı arayüzü (GUI) ve olay yönetimi |
| **System.Speech** | 8.0.0+ | `System.Speech.Synthesis` (TTS) ve `System.Speech.Recognition` (STT) motorları |
| **System.IO** | Yerleşik .NET | `File`, `StreamWriter`, `OpenFileDialog`, `SaveFileDialog` dosya işlemleri |
| **System.ComponentModel** | Yerleşik .NET | `BindingList` ile arayüze reaktif veri bağlama |

---

## 🏗 Mimari Yapı ve Nesne Tabanlı Tasarım (OOP)

Uygulama, sorumlulukların ayrılması (Separation of Concerns) ve tek sorumluluk prensibi (Single Responsibility Principle) gözetilerek katmanlı bir mimariyle tasarlanmıştır:

```
YMH219-SpeechApp/
├── .gitignore                      # bin/, obj/, .vs/ derleme filtreleri
├── YMH219-SpeechApp.sln            # Visual Studio Çözüm Dosyası
├── README.md                       # Ayrıntılı proje dokümantasyonu
├── screenshots/                    # Uygulama ekran görüntüleri
│   ├── 01_tts_main.png
│   ├── 02_stt_main.png
│   └── 03_about_student.png
├── scripts/                        # Hızlı derleme ve çalıştırma betikleri
│   ├── build.bat
│   └── run.bat
└── src/
    └── SpeechApp/
        ├── Models/                 # Veri modelleri ve durum sınıfları
        │   ├── AppStatus.cs        # Uygulama durum enum'ı (Idle, Speaking, Paused, Listening, Error)
        │   ├── SpeechSource.cs     # İşlem kaynağı enum'ı (TextToSpeech, SpeechToText, System)
        │   ├── SpeechLogEntry.cs   # Zaman damgalı konuşma geçmişi modeli
        │   ├── VoiceModel.cs       # Sistemde yüklü TTS ses profili modeli
        │   └── RecognizerInfoModel.cs # Yüklü STT tanıma motoru bilgisi
        ├── Services/
        │   ├── Interfaces/         # Arayüzler (Soyutlama / Abstraction)
        │   │   ├── ITextToSpeechService.cs
        │   │   ├── ISpeechToTextService.cs
        │   │   └── IFileManagerService.cs
        │   ├── TextToSpeechService.cs   # TTS sentezleme motoru implementasyonu
        │   ├── SpeechToTextService.cs   # STT tanıma motoru & mikrofon yönetimi
        │   └── FileManagerService.cs    # Dosya okuma/yazma ve dışa aktarma servisi
        ├── Forms/
        │   ├── MainForm.cs         # Form kontrolcü mantığı ve olay bağlama
        │   └── MainForm.Designer.cs# Modern arayüz tasarımı ve bileşen hiyerarşisi
        ├── ScreenshotGenerator.cs  # Otomatik ekran görüntüsü oluşturucu
        └── Program.cs              # Uygulama başlangıç noktası (STAThread)
```

### OOP Prensipleri Kullanımı:
- **Kapsülleme (Encapsulation):** `SpeechSynthesizer` ve `SpeechRecognitionEngine` doğrudan form içinde çağrılmaz; özel alanlarla ve olay tabanlı servis sınıfları (`TextToSpeechService`, `SpeechToTextService`) arkasında gizlenir.
- **Soyutlama (Abstraction):** `ITextToSpeechService`, `ISpeechToTextService` ve `IFileManagerService` arayüzleri ile form sadece servis sözleşmelerine bağımlıdır.
- **Polimorfizm ve Tip Güvenliği:** Durumlar `AppStatus` numaralandırmasıyla yönetilir; log modelleri kendi ToString ve biçimlendirme kurallarını uygular.
- **Kaynak Yönetimi (IDisposable):** `SpeechSynthesizer` ve `SpeechRecognitionEngine` gibi yönetilmeyen SAPI kaynakları form kapanışında `Dispose()` ile güvenle serbest bırakılır.

---

## ✨ Uygulama Özellikleri

### 1. Asgari Uygulama Gereksinimleri (Föy Uyumluluğu)
- [x] **Text-to-Speech:** Kullanıcı metin kutusundaki metni sesli olarak dinleyebilir.
- [x] **TTS Kontrolleri:** Başlat (Seslendir), Duraklat/Devam Et, Durdur ve Temizle butonları eksiksiz çalışır.
- [x] **Speech-to-Text:** Mikrofon üzerinden alınan konuşmalar gerçek zamanlı olarak metin alanına aktarılır.
- [x] **Anlaşılır Hata Mesajları:** Mikrofon bulunamadığında veya konuşma servisine erişilemediğinde kullanıcıya dostça ve açıklayıcı uyarı diyalogları sunulur.
- [x] **Aktif İşlem Göstergesi:** Üst başlıkta yer alan renkli durum rozeti (`● HAZIR`, `▶ SESLENDİRİLİYOR`, `⏸ DURAKLATILDI`, `🎙 DİNLENİYOR`, `✖ HATA`) ve alt durum çubuğu ile hangi işlemin aktif olduğu net olarak gösterilir.

### 2. İsteğe Bağlı Geliştirmeler (Ek Puan Kapsamı)
- [x] **Ses Seçimi (Voice Selection):** Sistemde kurulu tüm TTS sesleri (örn. *Microsoft Zira Desktop*, *Microsoft David*) otomatik taranır ve ComboBox üzerinden seçilebilir.
- [x] **Ses Hızı ve Seviyesi Ayarı:** Konuşma hızı (-10 ile +10) ve ses seviyesi (%0 ile %100) TrackBar sürgüleri ile anlık olarak ayarlanabilir.
- [x] **Dosyadan Metin Yükleme & Kaydetme:** Hem TTS metni hem de mikrofondan tanınan STT metni UTF-8 formatında `.txt` dosyasına kaydedilebilir veya dosyadan açılabilir.
- [x] **Zaman Damgalı Tanıma Geçmişi:** Yapılan her konuşma tanıma işlemi saat, kaynak ve doğruluk güven yüzdesi (Confidence Score, örn. *%96*) ile ListBox üzerinde listelenir.
- [x] **Log Dışa Aktarma:** Tüm konuşma ve seslendirme geçmişi tarih/saat damgalı profesyonel bir metin raporu olarak `.txt` veya `.log` şeklinde dışa aktarılabilir.
- [x] **Test / Simülasyon Desteği:** Donanım mikrofonu bağlı olmayan veya Windows konuşma paketi bulunmayan ortamlarda tek tıkla test yapılabilmesi için simülasyon butonu eklenmiştir.

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- **İşletim Sistemi:** Windows 10 veya Windows 11 (64-bit)
- **.NET SDK:** .NET 10.0 SDK (`src/SpeechApp/SpeechApp.csproj` hedefi: `net10.0-windows`)
- **Geliştirme Ortamı (İsteğe bağlı):** Visual Studio 2022 veya Visual Studio Code

### Adım 1: Depoyu Klonlayın
```bash
git clone https://github.com/grknozkan/YMH219-SpeechApp.git
cd YMH219-SpeechApp
```

### Adım 2: Çözümü Derleyin
```bash
dotnet build YMH219-SpeechApp.sln
```
*(Alternatif olarak `scripts/build.bat` çift tıklanarak çalıştırılabilir.)*

### Adım 3: Uygulamayı Başlatın
```bash
dotnet run --project src/SpeechApp/SpeechApp.csproj
```
*(Alternatif olarak `scripts/run.bat` çift tıklanarak çalıştırılabilir veya Visual Studio'da `YMH219-SpeechApp.sln` açılarak F5 tuşuna basılabilir.)*

---

## 🔍 Test ve Kullanım Senaryoları

1. **Metin Seslendirme (TTS) Testi:**
   - "Metinden Sese" sekmesine geçin.
   - Örnek bir metin yazın veya **"💡 Örnek"** butonuna tıklayarak hazır metin yükleyin.
   - İsteğe bağlı olarak konuşma hızını ve ses düzeyini ayarlayın.
   - **"▶ Başlat (Seslendir)"** butonuna tıklayın; okunan kelimelerin sağ taraftaki panelde anlık gösterildiğini ve durum çubuğunun güncellendiğini gözlemleyin.
   - Seslendirme esnasında **"⏸ Duraklat"** ve **"⏹ Durdur"** butonlarını test edin.

2. **Konuşma Tanıma (STT) Testi:**
   - "Sesten Metne" sekmesine geçin.
   - **"🎙 Dinlemeyi Başlat"** butonuna basın. (Mikrofonunuz bağlıysa konuşmanız metin kutusuna dökülecektir; mikrofon bağlı değilse anlaşılır uyarı mesajı çıkacaktır.)
   - Eğer mikrofonunuz yoksa veya sistemi hızlıca test etmek istiyorsanız alttaki **"🧪 Örnek Ses Girdisi Simüle Et"** butonuna tıklayarak tanıma ve geçmiş mekanizmasını deneyimleyebilirsiniz.
   - Tanınan metni **"💾 Metni Kaydet"** butonu ile dosyaya yazdırabilirsiniz.

3. **Geçmiş Dışa Aktarma Testi:**
   - Yapılan işlemler sağ taraftaki "Zaman Damgalı Tanıma Geçmişi" listesine otomatik düşer.
   - **"📜 Geçmişi TXT Olarak Kaydet"** butonuna tıklayarak tüm günlüğü rapor halinde kaydedebilirsiniz.

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- **Windows SAPI Dil Paketleri:** `System.Speech.Recognition`, Windows işletim sisteminde yüklü masaüstü konuşma tanıma motorlarına (SAPI Desktop Recognizer) ihtiyaç duyar. Bazı Windows sürümlerinde varsayılan olarak yalnızca İngilizce masaüstü SAPI motoru gelir. Uygulama sistemde motor bulamadığında çökmeyi önleyecek şekilde tasarlanmış, kullanıcıyı bilgilendirici mesajla karşılayarak simülasyon test imkanı sunmuştur.
- **Mikrofon İzinleri:** Mikrofon kullanımında Windows Ayarları > Gizlilik ve Güvenlik > Mikrofon erişiminin açık olması gerekmektedir; erişim kapalıysa uygulama kullanıcıyı yönlendirir.

---

## 📋 Teslim Kontrol Listesi

- [x] Depo adı föyde belirtilen `YMH219-SpeechApp` olarak adlandırıldı.
- [x] Gereksiz derleme klasörleri (`bin/`, `obj/`, `.vs/`) `.gitignore` ile hariç tutuldu.
- [x] README.md dosyası tüm zorunlu başlıkları ve en az iki ekran görüntüsünü içeriyor.
- [x] Aşamalı ve anlamlı Git commit geçmişi oluşturuldu.
- [x] Uygulama farklı ortamlarda sorunsuz derlenebilir ve çalışabilir durumda test edildi.
