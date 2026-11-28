using SpeechApp.Models;

namespace SpeechApp.Services.Interfaces;

/// <summary>
/// Metinden sese (Text-to-Speech) dönüştürme işlemlerini yöneten servis arayüzü.
/// </summary>
public interface ITextToSpeechService : IDisposable
{
    /// <summary>
    /// Servisin mevcut durumu (Idle, Speaking, Paused, Error).
    /// </summary>
    AppStatus CurrentStatus { get; }

    /// <summary>
    /// Konuşma hızı (-10 ile +10 arası).
    /// </summary>
    int Rate { get; set; }

    /// <summary>
    /// Ses yüksekliği (0 ile 100 arası).
    /// </summary>
    int Volume { get; set; }

    /// <summary>
    /// Sistemde kullanılabilir TTS seslerinin listesi.
    /// </summary>
    IReadOnlyList<VoiceModel> AvailableVoices { get; }

    /// <summary>
    /// Aktif olarak seçilmiş TTS sesi.
    /// </summary>
    VoiceModel? SelectedVoice { get; set; }

    /// <summary>
    /// Seslendirme başladığında tetiklenen olay.
    /// </summary>
    event EventHandler<string>? SpeakStarted;

    /// <summary>
    /// Seslendirme tamamlandığında veya durdurulduğunda tetiklenen olay.
    /// </summary>
    event EventHandler<string>? SpeakCompleted;

    /// <summary>
    /// Seslendirme sırasında okunan anlık kelimeyi bildiren olay.
    /// </summary>
    event EventHandler<string>? SpeakProgress;

    /// <summary>
    /// Servis durumu değiştiğinde tetiklenen olay.
    /// </summary>
    event EventHandler<AppStatus>? StateChanged;

    /// <summary>
    /// Hata oluştuğunda tetiklenen olay.
    /// </summary>
    event EventHandler<string>? ErrorOccurred;

    /// <summary>
    /// Verilen metni asenkron olarak seslendirir.
    /// </summary>
    /// <param name="text">Seslendirilecek metin.</param>
    void Speak(string text);

    /// <summary>
    /// Aktif seslendirmeyi duraklatır.
    /// </summary>
    void Pause();

    /// <summary>
    /// Duraklatılmış seslendirmeyi kaldığı yerden devam ettirir.
    /// </summary>
    void Resume();

    /// <summary>
    /// Aktif seslendirmeyi tamamen durdurur.
    /// </summary>
    void Stop();
}
