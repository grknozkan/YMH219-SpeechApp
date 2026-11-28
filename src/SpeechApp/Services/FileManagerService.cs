using System.Text;
using SpeechApp.Models;
using SpeechApp.Services.Interfaces;

namespace SpeechApp.Services;

/// <summary>
/// Metin dosyası okuma, yazma ve konuşma geçmişini dışa aktarma işlemlerini gerçekleştiren servis sınıfı.
/// </summary>
public class FileManagerService : IFileManagerService
{
    public bool SaveText(string text, out string? savedPath)
    {
        savedPath = null;
        try
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
                DefaultExt = "txt",
                Title = "Metni Dosyaya Kaydet",
                FileName = $"KonusmaMetni_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, text, Encoding.UTF8);
                savedPath = sfd.FileName;
                return true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya kaydedilirken bir hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        return false;
    }

    public bool LoadText(out string? content, out string? loadedPath)
    {
        content = null;
        loadedPath = null;
        try
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
                Title = "Metin Dosyası Aç"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                content = File.ReadAllText(ofd.FileName, Encoding.UTF8);
                loadedPath = ofd.FileName;
                return true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya okunurken bir hata oluştu:\n{ex.Message}", "Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        return false;
    }

    public bool ExportLog(IEnumerable<SpeechLogEntry> entries, out string? savedPath)
    {
        savedPath = null;
        try
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyaları (*.txt)|*.txt|Log Dosyaları (*.log)|*.log|Tüm Dosyalar (*.*)|*.*",
                DefaultExt = "txt",
                Title = "Konuşma Geçmişini Dışa Aktar",
                FileName = $"KonusmaGecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("================================================================================");
                sb.AppendLine(" YMH219 SpeechApp - Konuşma ve Ses Geçmişi Günlüğü");
                sb.AppendLine($" Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine("================================================================================");
                sb.AppendLine();

                foreach (var entry in entries)
                {
                    sb.AppendLine(entry.FormattedText);
                }

                sb.AppendLine();
                sb.AppendLine("================================================================================");
                sb.AppendLine($" Toplam Kayıt Sayısı: {entries.Count()}");
                sb.AppendLine("================================================================================");

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                savedPath = sfd.FileName;
                return true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Log geçmişi kaydedilirken hata oluştu:\n{ex.Message}", "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        return false;
    }
}
