using YMH219_FaceRecognition.Forms;

namespace YMH219_FaceRecognition;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
