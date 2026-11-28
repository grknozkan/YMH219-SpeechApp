namespace SpeechApp.Models;

/// <summary>
/// Uygulamanın anlık konuşma ve dinleme durumlarını belirten durum numaralandırması.
/// </summary>
public enum AppStatus
{
    /// <summary>
    /// Boşta, herhangi bir işlem yapılmıyor.
    /// </summary>
    Idle,

    /// <summary>
    /// Metin seslendiriliyor (Text-to-Speech aktif).
    /// </summary>
    Speaking,

    /// <summary>
    /// Seslendirme duraklatıldı.
    /// </summary>
    Paused,

    /// <summary>
    /// Mikrofon dinleniyor ve konuşma tanınıyor (Speech-to-Text aktif).
    /// </summary>
    Listening,

    /// <summary>
    /// Hata oluştu (Mikrofon erişilemedi, servis hatası vb.).
    /// </summary>
    Error
}
