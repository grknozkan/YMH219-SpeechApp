using System.Speech.Recognition;
using SpeechApp.Models;
using SpeechApp.Services.Interfaces;

namespace SpeechApp.Services;

/// <summary>
/// System.Speech.Recognition altyapısını kullanarak mikrofondan gelen konuşmayı metne dönüştüren servis sınıfı.
/// Sistemde motor bulunmaması veya mikrofon erişim hatası durumunda anlaşılır geri bildirim ve simülasyon desteği sunar.
/// </summary>
public class SpeechToTextService : ISpeechToTextService
{
    private SpeechRecognitionEngine? _recognitionEngine;
    private readonly List<RecognizerInfoModel> _availableRecognizers = new();
    private RecognizerInfoModel? _selectedRecognizer;
    private AppStatus _currentStatus = AppStatus.Idle;
    private bool _isListening;
    private bool _isDisposed;

    public AppStatus CurrentStatus
    {
        get => _currentStatus;
        private set
        {
            if (_currentStatus != value)
            {
                _currentStatus = value;
                StateChanged?.Invoke(this, _currentStatus);
            }
        }
    }

    public bool IsListening => _isListening;
    public bool IsEngineAvailable => _availableRecognizers.Count > 0;
    public IReadOnlyList<RecognizerInfoModel> AvailableRecognizers => _availableRecognizers.AsReadOnly();

    public RecognizerInfoModel? SelectedRecognizer
    {
        get => _selectedRecognizer;
        set
        {
            if (_selectedRecognizer != value)
            {
                _selectedRecognizer = value;
                if (_isListening)
                {
                    StopListening();
                }
                RebuildEngine();
            }
        }
    }

    public bool IsSimulationMode { get; set; }

    public event EventHandler<SpeechLogEntry>? SpeechRecognized;
    public event EventHandler<string>? SpeechHypothesized;
    public event EventHandler<AppStatus>? StateChanged;
    public event EventHandler<string>? ErrorOccurred;

    public SpeechToTextService()
    {
        DiscoverRecognizers();
        InitializeEngine();
    }

    private void DiscoverRecognizers()
    {
        _availableRecognizers.Clear();
        try
        {
            var installed = SpeechRecognitionEngine.InstalledRecognizers();
            foreach (var rec in installed)
            {
                _availableRecognizers.Add(new RecognizerInfoModel(
                    rec.Id,
                    rec.Name,
                    rec.Culture.DisplayName,
                    rec.Description
                ));
            }

            if (_availableRecognizers.Count > 0)
            {
                _selectedRecognizer = _availableRecognizers[0];
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, $"Konuşma tanıma motorları taranırken hata: {ex.Message}");
        }
    }

    private void InitializeEngine()
    {
        if (_availableRecognizers.Count == 0)
        {
            // Sistemde masaüstü SAPI tanıma motoru bulunamadı (Örn: Türkçe Windows tek dil kurulumu)
            // Simülasyon modunu aktif edilebilir kılarak uygulamanın çökmesini engelliyoruz.
            IsSimulationMode = true;
            return;
        }

        RebuildEngine();
    }

    private void RebuildEngine()
    {
        try
        {
            if (_recognitionEngine != null)
            {
                _recognitionEngine.SpeechRecognized -= OnSpeechRecognized;
                _recognitionEngine.SpeechHypothesized -= OnSpeechHypothesized;
                _recognitionEngine.RecognizeCompleted -= OnRecognizeCompleted;
                _recognitionEngine.Dispose();
                _recognitionEngine = null;
            }

            if (_selectedRecognizer == null) return;

            // Seçili motora uygun SpeechRecognitionEngine oluştur
            var recInfo = SpeechRecognitionEngine.InstalledRecognizers()
                .FirstOrDefault(r => r.Id == _selectedRecognizer.Id);

            if (recInfo != null)
            {
                _recognitionEngine = new SpeechRecognitionEngine(recInfo);
            }
            else
            {
                _recognitionEngine = new SpeechRecognitionEngine();
            }

            // Genel dikte dilbilgisi (DictationGrammar) yükle
            var dictation = new DictationGrammar();
            _recognitionEngine.LoadGrammar(dictation);

            _recognitionEngine.SpeechRecognized += OnSpeechRecognized;
            _recognitionEngine.SpeechHypothesized += OnSpeechHypothesized;
            _recognitionEngine.RecognizeCompleted += OnRecognizeCompleted;
        }
        catch (Exception ex)
        {
            CurrentStatus = AppStatus.Error;
            ErrorOccurred?.Invoke(this, $"Konuşma tanıma motoru yapılandırılırken hata: {ex.Message}");
        }
    }

    public void StartListening()
    {
        if (_isListening) return;

        if (IsSimulationMode || _availableRecognizers.Count == 0 || _recognitionEngine == null)
        {
            if (_availableRecognizers.Count == 0 && !IsSimulationMode)
            {
                CurrentStatus = AppStatus.Error;
                ErrorOccurred?.Invoke(this,
                    "Sisteminizde yüklü bir Windows Konuşma Tanıma (Speech Recognition) motoru bulunamadı.\n" +
                    "Aşağıdaki 'Test/Simülasyon Modu' butonunu kullanarak sesli girdi akışını simüle edebilir veya Windows Ayarları'ndan konuşma tanıma dil paketini yükleyebilirsiniz.");
                return;
            }

            // Simülasyon dinleme modunu başlat
            _isListening = true;
            CurrentStatus = AppStatus.Listening;
            return;
        }

        try
        {
            // Mikrofona bağlanmayı dene
            _recognitionEngine.SetInputToDefaultAudioDevice();
            _recognitionEngine.RecognizeAsync(RecognizeMode.Multiple);

            _isListening = true;
            CurrentStatus = AppStatus.Listening;
        }
        catch (InvalidOperationException ioEx)
        {
            CurrentStatus = AppStatus.Error;
            _isListening = false;
            ErrorOccurred?.Invoke(this,
                $"Mikrofon aygıtına erişilemedi!\nDetay: {ioEx.Message}\n\n" +
                "Lütfen bilgisayarınıza bir mikrofon bağlı olduğundan ve Windows Ayarları > Gizlilik > Mikrofon erişiminin açık olduğundan emin olunuz.");
        }
        catch (Exception ex)
        {
            CurrentStatus = AppStatus.Error;
            _isListening = false;
            ErrorOccurred?.Invoke(this, $"Konuşma tanıma başlatılırken beklenmedik bir hata oluştu:\n{ex.Message}");
        }
    }

    public void StopListening()
    {
        if (!_isListening) return;

        try
        {
            if (_recognitionEngine != null)
            {
                _recognitionEngine.RecognizeAsyncStop();
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, $"Dinleme durdurulurken hata oluştu: {ex.Message}");
        }
        finally
        {
            _isListening = false;
            CurrentStatus = AppStatus.Idle;
        }
    }

    public void SimulateVoiceInput(string sampleText, float confidence = 0.95f)
    {
        if (string.IsNullOrWhiteSpace(sampleText)) return;

        // Anlık hipotez bildir
        SpeechHypothesized?.Invoke(this, sampleText);

        // Tanıma tamamlandı log kaydı
        var entry = new SpeechLogEntry(SpeechSource.SpeechToText, sampleText, confidence);
        SpeechRecognized?.Invoke(this, entry);
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (e.Result == null || string.IsNullOrWhiteSpace(e.Result.Text)) return;

        var entry = new SpeechLogEntry(SpeechSource.SpeechToText, e.Result.Text, e.Result.Confidence);
        SpeechRecognized?.Invoke(this, entry);
    }

    private void OnSpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
    {
        if (e.Result == null || string.IsNullOrWhiteSpace(e.Result.Text)) return;

        SpeechHypothesized?.Invoke(this, e.Result.Text);
    }

    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        if (_isListening)
        {
            _isListening = false;
            CurrentStatus = AppStatus.Idle;
        }

        if (e.Error != null)
        {
            CurrentStatus = AppStatus.Error;
            ErrorOccurred?.Invoke(this, $"Tanıma işlemi hatayla sonlandı: {e.Error.Message}");
        }
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        try
        {
            if (_recognitionEngine != null)
            {
                _recognitionEngine.RecognizeAsyncCancel();
                _recognitionEngine.Dispose();
                _recognitionEngine = null;
            }
        }
        catch
        {
            // Sessizce geç
        }

        _isDisposed = true;
        GC.SuppressFinalize(this);
    }
}
