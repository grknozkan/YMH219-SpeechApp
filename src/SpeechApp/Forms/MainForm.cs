using System.ComponentModel;
using System.Text;
using SpeechApp.Models;
using SpeechApp.Services;
using SpeechApp.Services.Interfaces;

namespace SpeechApp.Forms;

public partial class MainForm : Form
{
    private readonly ITextToSpeechService _ttsService;
    private readonly ISpeechToTextService _sttService;
    private readonly IFileManagerService _fileManager;
    private readonly BindingList<SpeechLogEntry> _logEntries = new();

    private readonly string[] _samplePhrases = new[]
    {
        "Nesne Tabanlı Programlama dersi için geliştirilen Speech Studio uygulamasına hoş geldiniz. Bu uygulama ses ve metin arasında çift yönlü dönüşüm yapabilmektedir.",
        "C# ve Windows Forms teknolojileri ile geliştirilen bu projede System.Speech kütüphanesi kullanılmaktadır.",
        "Hello and welcome to Speech Studio! This application provides bidirectional speech-to-text and text-to-speech functionality.",
        "YMH219 Nesne Tabanlı Programlama laboratuvar ek ödevi: Başarılı bir şekilde seslendirildi."
    };

    private int _sampleIndex = 0;

    public MainForm()
    {
        InitializeComponent();

        // Servis nesnelerini başlat (OOP Nesne Yönelimli Tasarım)
        _ttsService = new TextToSpeechService();
        _sttService = new SpeechToTextService();
        _fileManager = new FileManagerService();

        SetupEventHandlers();
        InitializeFormData();
    }

    private void SetupEventHandlers()
    {
        // Form olayları
        this.FormClosing += MainForm_FormClosing;

        // TTS Servis Olayları
        _ttsService.SpeakStarted += TtsService_SpeakStarted;
        _ttsService.SpeakCompleted += TtsService_SpeakCompleted;
        _ttsService.SpeakProgress += TtsService_SpeakProgress;
        _ttsService.StateChanged += TtsService_StateChanged;
        _ttsService.ErrorOccurred += TtsService_ErrorOccurred;

        // STT Servis Olayları
        _sttService.SpeechRecognized += SttService_SpeechRecognized;
        _sttService.SpeechHypothesized += SttService_SpeechHypothesized;
        _sttService.StateChanged += SttService_StateChanged;
        _sttService.ErrorOccurred += SttService_ErrorOccurred;

        // TTS Arayüz Kontrol Butonları
        btnTTSSpeak.Click += (s, e) => StartTTS();
        btnTTSPause.Click += (s, e) => ToggleTTSPause();
        btnTTSStop.Click += (s, e) => StopTTS();
        btnTTSClear.Click += (s, e) => ClearTTSText();
        btnTTSLoadFile.Click += (s, e) => LoadFileToTTS();
        btnTTSSaveFile.Click += (s, e) => SaveTTSToFile();
        btnTTSSample.Click += (s, e) => LoadNextSamplePhrase();

        // TTS Ayar Kontrolleri
        cmbVoices.SelectedIndexChanged += CmbVoices_SelectedIndexChanged;
        tbRate.Scroll += TbRate_Scroll;
        tbVolume.Scroll += TbVolume_Scroll;

        // STT Arayüz Kontrol Butonları
        btnSTTStart.Click += (s, e) => StartSTT();
        btnSTTStop.Click += (s, e) => StopSTT();
        btnSTTClear.Click += (s, e) => ClearSTTText();
        btnSTTSave.Click += (s, e) => SaveSTTToFile();
        cmbRecognizers.SelectedIndexChanged += CmbRecognizers_SelectedIndexChanged;

        btnExportSTTLog.Click += (s, e) => ExportLog();
        btnClearSTTHistory.Click += (s, e) => ClearHistory();
        btnSimulateSTT.Click += (s, e) => SimulateSpeechInput();

        // Menü Olayları
        menuFileOpen.Click += (s, e) => LoadFileToTTS();
        menuFileSaveTTS.Click += (s, e) => SaveTTSToFile();
        menuFileSaveSTT.Click += (s, e) => SaveSTTToFile();
        menuFileExportLog.Click += (s, e) => ExportLog();
        menuFileExit.Click += (s, e) => Close();

        menuEditClearTTS.Click += (s, e) => ClearTTSText();
        menuEditClearSTT.Click += (s, e) => ClearSTTText();
        menuHelpAbout.Click += (s, e) => tabControl.SelectedTab = tabAbout;

        // Metin alanı karakter sayacı
        rtbTTSText.TextChanged += (s, e) =>
        {
            statusLabelCharCount.Text = $"Karakter: {rtbTTSText.Text.Length}";
        };
    }

    private void InitializeFormData()
    {
        // Log ListBox veri bağlama
        lbSTTHistory.DataSource = _logEntries;

        // TTS Seslerini yükle
        cmbVoices.Items.Clear();
        foreach (var voice in _ttsService.AvailableVoices)
        {
            cmbVoices.Items.Add(voice);
        }

        if (cmbVoices.Items.Count > 0)
        {
            cmbVoices.SelectedIndex = 0;
            statusLabelVoice.Text = $"Ses: {((VoiceModel)cmbVoices.SelectedItem!).Name}";
        }
        else
        {
            cmbVoices.Items.Add("Varsayılan Sistem Sesi");
            cmbVoices.SelectedIndex = 0;
            statusLabelVoice.Text = "Ses: Varsayılan";
        }

        // STT Motorlarını yükle
        cmbRecognizers.Items.Clear();
        foreach (var rec in _sttService.AvailableRecognizers)
        {
            cmbRecognizers.Items.Add(rec);
        }

        if (cmbRecognizers.Items.Count > 0)
        {
            cmbRecognizers.SelectedIndex = 0;
            lblSTTMicStatus.Text = "● Mikrofon Hazır (Kapalı)";
            lblSTTMicStatus.ForeColor = Color.Gray;
        }
        else
        {
            cmbRecognizers.Items.Add("Yüklü SAPI Motoru Yok (Simülasyon Aktif)");
            cmbRecognizers.SelectedIndex = 0;
            lblSTTMicStatus.Text = "● Test / Simülasyon Modu";
            lblSTTMicStatus.ForeColor = Color.DarkOrange;
        }

        // Örnek başlangıç metni yükle
        rtbTTSText.Text = _samplePhrases[0];

        // Hakkında sayfası metnini doldur
        PopulateAboutDetails();

        // Başlangıç durumu
        UpdateLiveStatus(AppStatus.Idle, "Uygulama hazır.");
    }

    private void PopulateAboutDetails()
    {
        var sb = new StringBuilder();
        sb.AppendLine("NESNE TABANLI PROGRAMLAMA (YMH 219) — EK UYGULAMA ÖDEVİ #6");
        sb.AppendLine("Proje Adı: YMH219-SpeechApp (Speech-to-Text & Text-to-Speech)");
        sb.AppendLine("==========================================================================");
        sb.AppendLine("ÖĞRENCİ BİLGİLERİ:");
        sb.AppendLine("  Adı Soyadı       : Gürkan Özkan");
        sb.AppendLine("  Öğrenci Numarası : 250542023");
        sb.AppendLine("  Bölüm            : Yazılım Mühendisliği");
        sb.AppendLine("  Ders             : Nesne Tabanlı Programlama (YMH 219)");
        sb.AppendLine("  GitHub Profili   : https://github.com/grknozkan");
        sb.AppendLine("  Depo Adı         : YMH219-SpeechApp");
        sb.AppendLine("  Teslim Tarihi    : 30 Kasım 2026");
        sb.AppendLine();
        sb.AppendLine("PROJENİN AMACI:");
        sb.AppendLine("Bu uygulama, C# ve Windows Forms teknolojileri kullanılarak nesne yönelimli");
        sb.AppendLine("programlama (OOP) prensipleri çerçevesinde ses ve metin arasında çift yönlü");
        sb.AppendLine("dönüşüm (Text-to-Speech ve Speech-to-Text) sağlamak amacıyla geliştirilmiştir.");
        sb.AppendLine();
        sb.AppendLine("KULLANILAN TEKNOLOJİLER & KÜTÜPHANELER:");
        sb.AppendLine("  • Dil / Çatı       : C# 12 / .NET 10.0-windows (Windows Forms)");
        sb.AppendLine("  • Konuşma API'si   : System.Speech (System.Speech.Synthesis & System.Speech.Recognition)");
        sb.AppendLine("  • Dosya I/O        : System.IO (File, StreamWriter, OpenFileDialog, SaveFileDialog)");
        sb.AppendLine("  • Veri Bağlama     : System.ComponentModel.BindingList");
        sb.AppendLine();
        sb.AppendLine("UYGULAMA MİMARİSİ VE NESNE TABANLI TASARIM (OOP):");
        sb.AppendLine("  1. Modeller (SpeechApp.Models):");
        sb.AppendLine("     - AppStatus (Uygulamanın anlık durumu: Idle, Speaking, Paused, Listening, Error)");
        sb.AppendLine("     - SpeechSource (TextToSpeech, SpeechToText, System)");
        sb.AppendLine("     - SpeechLogEntry (Zaman damgası, kaynak, tanınan metin ve güven puanı kapsülleme)");
        sb.AppendLine("     - VoiceModel (Yüklü TTS ses profili özellikleri)");
        sb.AppendLine("     - RecognizerInfoModel (Yüklü STT tanıma motoru bilgileri)");
        sb.AppendLine();
        sb.AppendLine("  2. Servis Arayüzleri & Kapsülleme (SpeechApp.Services.Interfaces):");
        sb.AppendLine("     - ITextToSpeechService: Speak, Pause, Resume, Stop, Rate, Volume, Voice yönetimi ve olayları");
        sb.AppendLine("     - ISpeechToTextService: StartListening, StopListening, Simülasyon, Motor/Mikrofon kontrolleri");
        sb.AppendLine("     - IFileManagerService: Metin dosyası okuma, yazma ve zaman damgalı log dışa aktarma");
        sb.AppendLine();
        sb.AppendLine("  3. Hata Yönetimi ve Donanım Kontrolü:");
        sb.AppendLine("     - Mikrofona erişilemediğinde veya donanım bulunamadığında anlaşılır hata mesajı gösterilir.");
        sb.AppendLine("     - Sistemde SAPI konuşma tanıma dili kurulu olmadığında uygulama çökmez; kullanıcı bilgilendirilir");
        sb.AppendLine("       ve dahili simülasyon testi imkanı sağlanır.");
        sb.AppendLine();
        sb.AppendLine("İSTEĞE BAĞLI GELİŞTİRMELERİN TÜMÜ EKLENMİŞTİR:");
        sb.AppendLine("  [✓] Ses hızı (Rate: -10 ile +10) ve ses seviyesi (Volume: 0 ile 100) ayarı");
        sb.AppendLine("  [✓] Yüklü sistem sesleri arasından seçim yapabilme (Voice Selection)");
        sb.AppendLine("  [✓] Hem TTS hem STT metinlerini .txt formatında dosyaya kaydetme ve açma");
        sb.AppendLine("  [✓] Konuşma tanıma sonuçlarını zaman damgası ve güven skoruyla listeleme");
        sb.AppendLine("  [✓] Tüm konuşma günlüğünü zaman damgalarıyla .txt veya .log olarak dışa aktarma");

        txtAboutDetails.Text = sb.ToString();
    }

    #region TTS İşlemleri

    private void StartTTS()
    {
        string text = rtbTTSText.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            MessageBox.Show("Lütfen seslendirilmesi için bir metin giriniz veya 'Örnek' butonuna tıklayınız.",
                "Metin Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _ttsService.Speak(text);
        AddLog(SpeechSource.TextToSpeech, $"Seslendirme başlatıldı ({text.Length} karakter): {(text.Length > 40 ? text.Substring(0, 40) + "..." : text)}");
    }

    private void ToggleTTSPause()
    {
        if (_ttsService.CurrentStatus == AppStatus.Speaking)
        {
            _ttsService.Pause();
            btnTTSPause.Text = "▶ Devam Et";
            btnTTSPause.BackColor = Color.FromArgb(39, 174, 96);
        }
        else if (_ttsService.CurrentStatus == AppStatus.Paused)
        {
            _ttsService.Resume();
            btnTTSPause.Text = "⏸ Duraklat";
            btnTTSPause.BackColor = Color.FromArgb(243, 156, 18);
        }
    }

    private void StopTTS()
    {
        _ttsService.Stop();
        btnTTSPause.Text = "⏸ Duraklat";
        btnTTSPause.BackColor = Color.FromArgb(243, 156, 18);
        lblTTSCurrentWord.Text = "—";
        pbTTSActivity.Value = 0;
        AddLog(SpeechSource.System, "Seslendirme kullanıcı tarafından durduruldu.");
    }

    private void ClearTTSText()
    {
        if (_ttsService.CurrentStatus == AppStatus.Speaking || _ttsService.CurrentStatus == AppStatus.Paused)
        {
            _ttsService.Stop();
        }
        rtbTTSText.Clear();
        lblTTSCurrentWord.Text = "—";
        pbTTSActivity.Value = 0;
    }

    private void LoadFileToTTS()
    {
        if (_fileManager.LoadText(out string? content, out string? path) && content != null)
        {
            rtbTTSText.Text = content;
            tabControl.SelectedTab = tabTTS;
            AddLog(SpeechSource.System, $"Dosyadan metin yüklendi: {Path.GetFileName(path)}");
        }
    }

    private void SaveTTSToFile()
    {
        if (string.IsNullOrWhiteSpace(rtbTTSText.Text))
        {
            MessageBox.Show("Kaydedilecek metin bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_fileManager.SaveText(rtbTTSText.Text, out string? path))
        {
            AddLog(SpeechSource.System, $"Metin kaydedildi: {Path.GetFileName(path)}");
            MessageBox.Show($"Metin başarıyla kaydedildi:\n{path}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void LoadNextSamplePhrase()
    {
        rtbTTSText.Text = _samplePhrases[_sampleIndex];
        _sampleIndex = (_sampleIndex + 1) % _samplePhrases.Length;
    }

    private void CmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbVoices.SelectedItem is VoiceModel voice)
        {
            _ttsService.SelectedVoice = voice;
            statusLabelVoice.Text = $"Ses: {voice.Name}";
        }
    }

    private void TbRate_Scroll(object? sender, EventArgs e)
    {
        _ttsService.Rate = tbRate.Value;
        lblRateVal.Text = tbRate.Value switch
        {
            < 0 => $"Yavaş ({tbRate.Value})",
            0 => "Normal (0)",
            > 0 => $"Hızlı (+{tbRate.Value})"
        };
    }

    private void TbVolume_Scroll(object? sender, EventArgs e)
    {
        _ttsService.Volume = tbVolume.Value;
        lblVolumeVal.Text = $"%{tbVolume.Value}";
    }

    #endregion

    #region STT İşlemleri

    private void StartSTT()
    {
        // Eğer TTS çalıyorsa durdur
        if (_ttsService.CurrentStatus == AppStatus.Speaking || _ttsService.CurrentStatus == AppStatus.Paused)
        {
            _ttsService.Stop();
        }

        _sttService.StartListening();
    }

    private void StopSTT()
    {
        _sttService.StopListening();
    }

    private void ClearSTTText()
    {
        rtbSTTText.Clear();
        lblLiveHypothesis.Text = "—";
    }

    private void SaveSTTToFile()
    {
        if (string.IsNullOrWhiteSpace(rtbSTTText.Text))
        {
            MessageBox.Show("Kaydedilecek tanınmış metin bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_fileManager.SaveText(rtbSTTText.Text, out string? path))
        {
            AddLog(SpeechSource.System, $"STT metni kaydedildi: {Path.GetFileName(path)}");
            MessageBox.Show($"Tanınan metin başarıyla kaydedildi:\n{path}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void CmbRecognizers_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbRecognizers.SelectedItem is RecognizerInfoModel rec)
        {
            _sttService.SelectedRecognizer = rec;
        }
    }

    private void SimulateSpeechInput()
    {
        string[] demoPhrases = new[]
        {
            "Merhaba, bu sistem konuşma tanıma testi için simüle edilmiştir.",
            "Nesne Tabanlı Programlama dersi altıncı ödevi başarıyla çalışıyor.",
            "Speech to text modülü ses girişini başarıyla metne dönüştürdü.",
            "Yazılım Mühendisliği bölümü öğrenci projesi."
        };

        var rand = new Random();
        string phrase = demoPhrases[rand.Next(demoPhrases.Length)];
        float confidence = (float)(0.90 + rand.NextDouble() * 0.09); // %90 - %99 güven

        _sttService.SimulateVoiceInput(phrase, confidence);
    }

    private void ExportLog()
    {
        if (_logEntries.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak konuşma geçmişi kaydı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_fileManager.ExportLog(_logEntries, out string? path))
        {
            MessageBox.Show($"Konuşma günlüğü başarıyla dışa aktarıldı:\n{path}", "Dışa Aktarma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void ClearHistory()
    {
        _logEntries.Clear();
    }

    #endregion

    #region Servis Olay Dinleyicileri (Event Handlers)

    private void TtsService_SpeakStarted(object? sender, string message)
    {
        SafeInvoke(() =>
        {
            btnTTSSpeak.Enabled = false;
            btnTTSPause.Enabled = true;
            btnTTSPause.Text = "⏸ Duraklat";
            btnTTSPause.BackColor = Color.FromArgb(243, 156, 18);
            btnTTSStop.Enabled = true;
            pbTTSActivity.Value = 50;
            UpdateLiveStatus(AppStatus.Speaking, "Metin seslendiriliyor...");
        });
    }

    private void TtsService_SpeakCompleted(object? sender, string message)
    {
        SafeInvoke(() =>
        {
            btnTTSSpeak.Enabled = true;
            btnTTSPause.Enabled = false;
            btnTTSStop.Enabled = false;
            lblTTSCurrentWord.Text = "—";
            pbTTSActivity.Value = 0;
            UpdateLiveStatus(AppStatus.Idle, "Seslendirme tamamlandı. Hazır.");
            AddLog(SpeechSource.System, message);
        });
    }

    private void TtsService_SpeakProgress(object? sender, string word)
    {
        SafeInvoke(() =>
        {
            lblTTSCurrentWord.Text = word;
            // Küçük bir görsel ilerleme dalgalanması
            pbTTSActivity.Value = (pbTTSActivity.Value + 15) % 100;
        });
    }

    private void TtsService_StateChanged(object? sender, AppStatus status)
    {
        SafeInvoke(() =>
        {
            if (status == AppStatus.Paused)
            {
                UpdateLiveStatus(AppStatus.Paused, "Seslendirme duraklatıldı.");
            }
        });
    }

    private void TtsService_ErrorOccurred(object? sender, string error)
    {
        SafeInvoke(() =>
        {
            UpdateLiveStatus(AppStatus.Error, "TTS Hatası: " + error);
            AddLog(SpeechSource.System, "HATA (TTS): " + error);
            MessageBox.Show(error, "Konuşma Motoru Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private void SttService_SpeechRecognized(object? sender, SpeechLogEntry entry)
    {
        SafeInvoke(() =>
        {
            // Tanınan metni metin alanına ekle
            if (rtbSTTText.Text.Length > 0 && !rtbSTTText.Text.EndsWith("\n") && !rtbSTTText.Text.EndsWith(" "))
            {
                rtbSTTText.AppendText(" ");
            }
            rtbSTTText.AppendText(entry.Text);
            lblLiveHypothesis.Text = entry.Text;

            // Log geçmişine ekle
            AddLog(entry);
        });
    }

    private void SttService_SpeechHypothesized(object? sender, string hypothesis)
    {
        SafeInvoke(() =>
        {
            lblLiveHypothesis.Text = $"{hypothesis} ...";
        });
    }

    private void SttService_StateChanged(object? sender, AppStatus status)
    {
        SafeInvoke(() =>
        {
            if (status == AppStatus.Listening)
            {
                btnSTTStart.Enabled = false;
                btnSTTStop.Enabled = true;
                lblSTTMicStatus.Text = "● Mikrofon Açık (Dinleniyor...)";
                lblSTTMicStatus.ForeColor = Color.FromArgb(231, 76, 60);
                UpdateLiveStatus(AppStatus.Listening, "Mikrofon dinleniyor...");
            }
            else if (status == AppStatus.Idle)
            {
                btnSTTStart.Enabled = true;
                btnSTTStop.Enabled = false;
                lblSTTMicStatus.Text = "● Mikrofon Kapalı (Hazır)";
                lblSTTMicStatus.ForeColor = Color.Gray;
                lblLiveHypothesis.Text = "—";
                UpdateLiveStatus(AppStatus.Idle, "Dinleme durduruldu. Hazır.");
            }
            else if (status == AppStatus.Error)
            {
                btnSTTStart.Enabled = true;
                btnSTTStop.Enabled = false;
                lblSTTMicStatus.Text = "● Hata";
                lblSTTMicStatus.ForeColor = Color.DarkRed;
                UpdateLiveStatus(AppStatus.Error, "STT Hatası");
            }
        });
    }

    private void SttService_ErrorOccurred(object? sender, string error)
    {
        SafeInvoke(() =>
        {
            UpdateLiveStatus(AppStatus.Error, "STT Hatası");
            AddLog(SpeechSource.System, "HATA (STT): " + error);
            MessageBox.Show(error, "Konuşma Tanıma (Mikrofon) Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    #endregion

    #region Yardımcı Metotlar

    private void UpdateLiveStatus(AppStatus status, string message)
    {
        statusLabelState.Text = $"Durum: {message}";

        switch (status)
        {
            case AppStatus.Speaking:
                lblLiveStatusBadge.Text = "▶ SESLENDİRİLİYOR";
                lblLiveStatusBadge.ForeColor = Color.White;
                lblLiveStatusBadge.BackColor = Color.FromArgb(41, 128, 185);
                break;
            case AppStatus.Paused:
                lblLiveStatusBadge.Text = "⏸ DURAKLATILDI";
                lblLiveStatusBadge.ForeColor = Color.White;
                lblLiveStatusBadge.BackColor = Color.FromArgb(243, 156, 18);
                break;
            case AppStatus.Listening:
                lblLiveStatusBadge.Text = "🎙 DİNLENİYOR";
                lblLiveStatusBadge.ForeColor = Color.White;
                lblLiveStatusBadge.BackColor = Color.FromArgb(231, 76, 60);
                break;
            case AppStatus.Error:
                lblLiveStatusBadge.Text = "✖ HATA";
                lblLiveStatusBadge.ForeColor = Color.White;
                lblLiveStatusBadge.BackColor = Color.FromArgb(192, 57, 43);
                break;
            case AppStatus.Idle:
            default:
                lblLiveStatusBadge.Text = "● HAZIR";
                lblLiveStatusBadge.ForeColor = Color.FromArgb(46, 204, 113);
                lblLiveStatusBadge.BackColor = Color.FromArgb(35, 45, 75);
                break;
        }
    }

    private void AddLog(SpeechSource source, string message)
    {
        var entry = new SpeechLogEntry(source, message);
        AddLog(entry);
    }

    private void AddLog(SpeechLogEntry entry)
    {
        _logEntries.Add(entry);
        // Otomatik son satıra kaydır
        lbSTTHistory.TopIndex = lbSTTHistory.Items.Count - 1;
    }

    private void SafeInvoke(Action action)
    {
        if (IsDisposed || Disposing) return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(action);
            }
            catch (ObjectDisposedException) { }
        }
        else
        {
            action();
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _ttsService.Dispose();
        _sttService.Dispose();
    }

    #endregion
}
