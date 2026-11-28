namespace SpeechApp.Models;

/// <summary>
/// Kayıt veya log girdisinin kaynağını belirtir.
/// </summary>
public enum SpeechSource
{
    /// <summary>
    /// Metinden sese dönüşüm işlemi.
    /// </summary>
    TextToSpeech,

    /// <summary>
    /// Sesten metne tanıma işlemi.
    /// </summary>
    SpeechToText,

    /// <summary>
    /// Sistem veya hata bildirimi.
    /// </summary>
    System
}
