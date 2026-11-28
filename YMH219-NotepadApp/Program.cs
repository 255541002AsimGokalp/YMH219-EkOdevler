using YMH219_NotepadApp.Forms;

namespace YMH219_NotepadApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
