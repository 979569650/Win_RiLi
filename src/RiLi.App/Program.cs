using System;
using System.Windows.Forms;

namespace RiLi;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Global Exception Handling
        Application.ThreadException += (s, e) => ShowError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowError(e.ExceptionObject as Exception);

        try
        {
            // Use ApplicationContext for Tray-only app
            Application.Run(new RiLiApplicationContext());
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    static void ShowError(Exception? ex)
    {
        MessageBox.Show($"发生未捕获异常:\n{ex?.Message}\n\n{ex?.StackTrace}", "RiLi 致命错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
