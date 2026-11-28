namespace SpeechApp.Models;

/// <summary>
/// Sistemde kurulu olan TTS (Text-to-Speech) ses bilgilerini temsil eden model sınıfı.
/// </summary>
public class VoiceModel
{
    public string Name { get; set; } = string.Empty;
    public string Culture { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Age { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public VoiceModel() { }

    public VoiceModel(string name, string culture, string gender, string age, string description)
    {
        Name = name;
        Culture = culture;
        Gender = gender;
        Age = age;
        Description = description;
    }

    public override string ToString()
    {
        return $"{Name} ({Culture} - {Gender})";
    }
}
