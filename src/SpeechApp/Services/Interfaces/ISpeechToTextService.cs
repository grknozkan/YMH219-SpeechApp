using SpeechApp.Models;

namespace SpeechApp.Services.Interfaces;

/// <summary>
/// Sesten metne (Speech-to-Text) tanıma işlemlerini yöneten servis arayüzü.
/// </summary>
public interface ISpeechToTextService : IDisposable
{
    /// <summary>
    /// Servisin mevcut durumu (Idle, Listening, Error).
    /// </summary>
    AppStatus CurrentStatus { get; }

    /// <summary>
    /// Mikrofonun aktif olarak dinleme yapıp yapmadığı.
    /// </summary>
    bool IsListening { get; }

    /// <summary>
    /// Sistemde çalışan bir konuşma tanıma motoru bulunup bulunmadığı.
    /// </summary>
    bool IsEngineAvailable { get; }

    /// <summary>
    /// Sistemde mevcut tanıma motorlarının listesi.
    /// </summary>
    IReadOnlyList<RecognizerInfoModel> AvailableRecognizers { get; }

    /// <summary>
    /// Aktif seçili tanıma motoru.
    /// </summary>
    RecognizerInfoModel? SelectedRecognizer { get; set; }

    /// <summary>
    /// Simülasyon modunun aktif olup olmadığı.
    /// Donanım mikrofonu veya Windows SAPI paketi olmayan sistemlerde test imkanı sağlar.
    /// </summary>
    bool IsSimulationMode { get; set; }

    /// <summary>
    /// Bir konuşma başarıyla tanındığında tetiklenen olay.
    /// </summary>
    event EventHandler<SpeechLogEntry>? SpeechRecognized;

    /// <summary>
    /// Konuşma sırasında anlık hipotez (canlı algılanan kelimeler) oluştuğunda tetiklenen olay.
    /// </summary>
    event EventHandler<string>? SpeechHypothesized;

    /// <summary>
    /// Servis durumu değiştiğinde tetiklenen olay.
    /// </summary>
    event EventHandler<AppStatus>? StateChanged;

    /// <summary>
    /// Mikrofon veya tanıma servisiyle ilgili bir hata oluştuğunda tetiklenen olay.
    /// </summary>
    event EventHandler<string>? ErrorOccurred;

    /// <summary>
    /// Mikrofon üzerinden konuşma dinlemeyi başlatır.
    /// </summary>
    void StartListening();

    /// <summary>
    /// Dinlemeyi durdurur.
    /// </summary>
    void StopListening();

    /// <summary>
    /// Test veya gösterim amacıyla sesli girdi simülasyonu yapar.
    /// </summary>
    /// <param name="sampleText">Simüle edilecek metin.</param>
    /// <param name="confidence">Güven puanı (0.0 - 1.0).</param>
    void SimulateVoiceInput(string sampleText, float confidence = 0.95f);
}
