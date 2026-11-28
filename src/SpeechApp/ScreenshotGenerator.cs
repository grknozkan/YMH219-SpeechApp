using System.Drawing;
using System.Drawing.Imaging;
using SpeechApp.Forms;

namespace SpeechApp;

public static class ScreenshotGenerator
{
    public static void GenerateScreenshots(string outputDir)
    {
        Directory.CreateDirectory(outputDir);

        using var form = new MainForm();
        form.Show(); // Show form to force layout and control initialization

        // 1. Ekran Görüntüsü: TTS Sekmesi
        var tabControl = form.Controls.Find("tabControl", true).FirstOrDefault() as TabControl;
        if (tabControl != null)
        {
            tabControl.SelectedIndex = 0;
            Application.DoEvents();
        }

        using (var bmp1 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp1, new Rectangle(0, 0, form.Width, form.Height));
            string path1 = Path.Combine(outputDir, "01_tts_main.png");
            bmp1.Save(path1, ImageFormat.Png);
            Console.WriteLine($"Screenshot saved: {path1}");
        }

        // 2. Ekran Görüntüsü: STT Sekmesi (Örnek tanıma geçmişi ile)
        if (tabControl != null)
        {
            tabControl.SelectedIndex = 1;
            // Birkaç örnek simülasyon işlet
            var btnSim = form.Controls.Find("btnSimulateSTT", true).FirstOrDefault() as Button;
            btnSim?.PerformClick();
            btnSim?.PerformClick();
            Application.DoEvents();
        }

        using (var bmp2 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp2, new Rectangle(0, 0, form.Width, form.Height));
            string path2 = Path.Combine(outputDir, "02_stt_main.png");
            bmp2.Save(path2, ImageFormat.Png);
            Console.WriteLine($"Screenshot saved: {path2}");
        }

        // 3. Ekran Görüntüsü: Proje & Öğrenci Bilgisi Sekmesi
        if (tabControl != null)
        {
            tabControl.SelectedIndex = 2;
            Application.DoEvents();
        }

        using (var bmp3 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp3, new Rectangle(0, 0, form.Width, form.Height));
            string path3 = Path.Combine(outputDir, "03_about_student.png");
            bmp3.Save(path3, ImageFormat.Png);
            Console.WriteLine($"Screenshot saved: {path3}");
        }

        form.Close();
    }
}
