using SpeechApp.Forms;

namespace SpeechApp;

internal static class Program
{
    /// <summary>
    ///  Uygulamanın ana giriş noktası (Main Entry Point).
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length > 0 && args[0] == "--screenshot")
        {
            string outputDir = args.Length > 1 ? args[1] : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\..\screenshots"));
            ScreenshotGenerator.GenerateScreenshots(outputDir);
            return;
        }

        Application.Run(new MainForm());
    }
}
