using System.Speech.Synthesis;
using SpeechApp.Models;
using SpeechApp.Services.Interfaces;

namespace SpeechApp.Services;

/// <summary>
/// System.Speech.Synthesis altyapısını kullanarak metinden sese dönüştürme işlemlerini yöneten servis sınıfı.
/// </summary>
public class TextToSpeechService : ITextToSpeechService
{
    private SpeechSynthesizer? _synthesizer;
    private readonly List<VoiceModel> _availableVoices = new();
    private VoiceModel? _selectedVoice;
    private AppStatus _currentStatus = AppStatus.Idle;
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

    public int Rate
    {
        get => _synthesizer?.Rate ?? 0;
        set
        {
            if (_synthesizer != null)
            {
                // -10 ile +10 aralığında sınırla
                int clamped = Math.Clamp(value, -10, 10);
                _synthesizer.Rate = clamped;
            }
        }
    }

    public int Volume
    {
        get => _synthesizer?.Volume ?? 100;
        set
        {
            if (_synthesizer != null)
            {
                // 0 ile 100 aralığında sınırla
                int clamped = Math.Clamp(value, 0, 100);
                _synthesizer.Volume = clamped;
            }
        }
    }

    public IReadOnlyList<VoiceModel> AvailableVoices => _availableVoices.AsReadOnly();

    public VoiceModel? SelectedVoice
    {
        get => _selectedVoice;
        set
        {
            if (value != null && _synthesizer != null)
            {
                try
                {
                    _synthesizer.SelectVoice(value.Name);
                    _selectedVoice = value;
                }
                catch (Exception ex)
                {
                    ErrorOccurred?.Invoke(this, $"Ses değiştirilemedi ({value.Name}): {ex.Message}");
                }
            }
        }
    }

    public event EventHandler<string>? SpeakStarted;
    public event EventHandler<string>? SpeakCompleted;
    public event EventHandler<string>? SpeakProgress;
    public event EventHandler<AppStatus>? StateChanged;
    public event EventHandler<string>? ErrorOccurred;

    public TextToSpeechService()
    {
        InitializeSynthesizer();
    }

    private void InitializeSynthesizer()
    {
        try
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SpeakStarted += OnSpeakStarted;
            _synthesizer.SpeakCompleted += OnSpeakCompleted;
            _synthesizer.SpeakProgress += OnSpeakProgress;
            _synthesizer.StateChanged += OnSynthesizerStateChanged;

            LoadInstalledVoices();
        }
        catch (Exception ex)
        {
            CurrentStatus = AppStatus.Error;
            ErrorOccurred?.Invoke(this, $"Konuşma motoru (TTS) başlatılırken hata oluştu: {ex.Message}");
        }
    }

    private void LoadInstalledVoices()
    {
        _availableVoices.Clear();
        if (_synthesizer == null) return;

        try
        {
            var installed = _synthesizer.GetInstalledVoices();
            foreach (var voice in installed)
            {
                if (voice.Enabled)
                {
                    var info = voice.VoiceInfo;
                    var model = new VoiceModel(
                        info.Name,
                        info.Culture.DisplayName,
                        info.Gender.ToString(),
                        info.Age.ToString(),
                        info.Description
                    );
                    _availableVoices.Add(model);
                }
            }

            if (_availableVoices.Count > 0)
            {
                _selectedVoice = _availableVoices[0];
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, $"Sistem sesleri listelenirken bir sorun oluştu: {ex.Message}");
        }
    }

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            ErrorOccurred?.Invoke(this, "Lütfen seslendirilmesi için bir metin giriniz.");
            return;
        }

        if (_synthesizer == null)
        {
            InitializeSynthesizer();
            if (_synthesizer == null)
            {
                ErrorOccurred?.Invoke(this, "Konuşma motoru kullanılamıyor.");
                return;
            }
        }

        try
        {
            // Eğer duraklatılmış durumdaysa, önce önceki işlemi temizle
            if (CurrentStatus == AppStatus.Paused)
            {
                _synthesizer.Resume();
                _synthesizer.SpeakAsyncCancelAll();
            }
            else if (CurrentStatus == AppStatus.Speaking)
            {
                _synthesizer.SpeakAsyncCancelAll();
            }

            CurrentStatus = AppStatus.Speaking;
            _synthesizer.SpeakAsync(text);
        }
        catch (Exception ex)
        {
            CurrentStatus = AppStatus.Error;
            ErrorOccurred?.Invoke(this, $"Metin seslendirilirken hata oluştu: {ex.Message}");
        }
    }

    public void Pause()
    {
        if (_synthesizer == null || CurrentStatus != AppStatus.Speaking) return;

        try
        {
            _synthesizer.Pause();
            CurrentStatus = AppStatus.Paused;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, $"Seslendirme duraklatılırken hata oluştu: {ex.Message}");
        }
    }

    public void Resume()
    {
        if (_synthesizer == null || CurrentStatus != AppStatus.Paused) return;

        try
        {
            _synthesizer.Resume();
            CurrentStatus = AppStatus.Speaking;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, $"Seslendirme devam ettirilirken hata oluştu: {ex.Message}");
        }
    }

    public void Stop()
    {
        if (_synthesizer == null) return;

        try
        {
            if (CurrentStatus == AppStatus.Paused)
            {
                _synthesizer.Resume();
            }

            _synthesizer.SpeakAsyncCancelAll();
            CurrentStatus = AppStatus.Idle;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, $"Seslendirme durdurulurken hata oluştu: {ex.Message}");
        }
    }

    private void OnSpeakStarted(object? sender, SpeakStartedEventArgs e)
    {
        CurrentStatus = AppStatus.Speaking;
        SpeakStarted?.Invoke(this, "Seslendirme başladı.");
    }

    private void OnSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        CurrentStatus = AppStatus.Idle;
        if (e.Error != null)
        {
            ErrorOccurred?.Invoke(this, $"Seslendirme hatası: {e.Error.Message}");
        }
        else
        {
            SpeakCompleted?.Invoke(this, e.Cancelled ? "Seslendirme durduruldu." : "Seslendirme başarıyla tamamlandı.");
        }
    }

    private void OnSpeakProgress(object? sender, SpeakProgressEventArgs e)
    {
        SpeakProgress?.Invoke(this, e.Text);
    }

    private void OnSynthesizerStateChanged(object? sender, StateChangedEventArgs e)
    {
        // Synthesizer durumu değiştikçe güncellenir
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        try
        {
            if (_synthesizer != null)
            {
                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.Dispose();
                _synthesizer = null;
            }
        }
        catch
        {
            // Temizleme sırasında sessizce devam et
        }

        _isDisposed = true;
        GC.SuppressFinalize(this);
    }
}
