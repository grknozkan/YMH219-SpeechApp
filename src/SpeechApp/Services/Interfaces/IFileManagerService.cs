using SpeechApp.Models;

namespace SpeechApp.Services.Interfaces;

/// <summary>
/// Metin dosyası okuma, yazma ve log dışa aktarma işlemlerini yöneten servis arayüzü.
/// </summary>
public interface IFileManagerService
{
    /// <summary>
    /// Verilen metni kullanıcının seçeceği bir .txt dosyasına kaydeder.
    /// </summary>
    /// <param name="text">Kaydedilecek metin.</param>
    /// <param name="savedPath">Kaydedilen dosya yolu (başarılıysa).</param>
    /// <returns>Kayıt başarılıysa true, iptal veya hata durumunda false.</returns>
    bool SaveText(string text, out string? savedPath);

    /// <summary>
    /// Kullanıcının seçeceği bir metin dosyasını okur.
    /// </summary>
    /// <param name="content">Dosyadan okunan metin.</param>
    /// <param name="loadedPath">Okunan dosya yolu.</param>
    /// <returns>Okuma başarılıysa true, iptal veya hata durumunda false.</returns>
    bool LoadText(out string? content, out string? loadedPath);

    /// <summary>
    /// Konuşma log geçmişini zaman damgalarıyla birlikte .txt formatında kaydeder.
    /// </summary>
    /// <param name="entries">Kaydedilecek log girdileri listesi.</param>
    /// <param name="savedPath">Kaydedilen dosya yolu.</param>
    /// <returns>Kayıt başarılıysa true, iptal veya hata durumunda false.</returns>
    bool ExportLog(IEnumerable<SpeechLogEntry> entries, out string? savedPath);
}
