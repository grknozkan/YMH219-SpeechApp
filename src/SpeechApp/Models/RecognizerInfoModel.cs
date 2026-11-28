namespace SpeechApp.Models;

/// <summary>
/// Sistemde kurulu veya desteklenen konuşma tanıma (STT) motor bilgilerini temsil eden model sınıfı.
/// </summary>
public class RecognizerInfoModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Culture { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public RecognizerInfoModel() { }

    public RecognizerInfoModel(string id, string name, string culture, string description)
    {
        Id = id;
        Name = name;
        Culture = culture;
        Description = description;
    }

    public override string ToString()
    {
        return $"{Name} [{Culture}]";
    }
}
