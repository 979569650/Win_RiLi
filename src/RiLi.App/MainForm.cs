using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace RiLi;

public class MainForm : Form
{
    private WebView2 _webView;
    private const int WidthPx = 460;
    private const int HeightPx = 520;

    public MainForm()
    {
        Text = "RiLi";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.White;
        Size = new Size(WidthPx, HeightPx);

        // Add shadow/border if possible (WinForms native shadow is tricky with None border, but let's stick to simple first)
        // We can draw a 1px border in OnPaint if we want, or just let WebView fill.
        // Users often like a border.
        Padding = new Padding(1); // Space for border
        BackColor = Color.Gray; // Border color

        InitializeWebView();
    }

    private async void InitializeWebView()
    {
        _webView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Color.White
        };
        Controls.Add(_webView);

        try
        {
            // Initialize environment
            // User Data Folder is required. We use a local folder.
            var userDataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebView2Data");
            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            
            await _webView.EnsureCoreWebView2Async(env);

            // Configure settings
            _webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            _webView.CoreWebView2.Settings.IsZoomControlEnabled = false;
            _webView.CoreWebView2.Settings.IsStatusBarEnabled = false;

            // Map the wwwroot folder to a virtual host
            // This requires CoreWebView2.SetVirtualHostNameToFolderMapping which is available in newer versions.
            // We used 1.0.2903.40 which supports it.
            string wwwroot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
            _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "rili.local", 
                wwwroot, 
                CoreWebView2HostResourceAccessKind.Allow
            );

            _webView.Source = new Uri("https://rili.local/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to initialize calendar view: {ex.Message}", "RiLi Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void ShowAsPopup()
    {
        var screen = Screen.PrimaryScreen;
        if (screen == null) return;
        
        var workingArea = screen.WorkingArea;
        int x = workingArea.Right - Width - 12;
        int y = workingArea.Bottom - Height - 12;
        
        Location = new Point(x, y);
        Show();
        Activate();
        
        // Focus WebView
        if (_webView != null && _webView.CoreWebView2 != null)
        {
            _webView.Focus();
        }
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        // Hide when focus is lost
        Hide();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnFormClosing(e);
    }
}
