namespace SpeechApp.Models;

/// <summary>
/// Konuşma tanıma veya seslendirme geçmişi için zaman damgalı günlük (log) kaydı.
/// </summary>
public class SpeechLogEntry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public SpeechSource Source { get; set; }
    public string Text { get; set; } = string.Empty;
    public float? Confidence { get; set; }

    public SpeechLogEntry() { }

    public SpeechLogEntry(SpeechSource source, string text, float? confidence = null)
    {
        Timestamp = DateTime.Now;
        Source = source;
        Text = text;
        Confidence = confidence;
    }

    /// <summary>
    /// Arayüzde veya log listesinde gösterilmek üzere biçimlendirilmiş metin satırı.
    /// </summary>
    public string FormattedText
    {
        get
        {
            string timeStr = Timestamp.ToString("HH:mm:ss");
            string sourceTag = Source switch
            {
                SpeechSource.TextToSpeech => "TTS (Seslendirildi)",
                SpeechSource.SpeechToText => Confidence.HasValue ? $"STT (%{(int)(Confidence.Value * 100)} Güven)" : "STT (Tanındı)",
                SpeechSource.System => "SİSTEM",
                _ => "GENEL"
            };

            return $"[{timeStr}] [{sourceTag}] {Text}";
        }
    }

    public override string ToString() => FormattedText;
}
