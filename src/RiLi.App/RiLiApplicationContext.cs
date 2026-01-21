using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace RiLi;

public class RiLiApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _notifyIcon;
    private readonly MainForm _mainForm;
    private readonly BigTrayForm _bigTrayForm;
    private readonly AppSettings _settings;
    private ToolStripMenuItem _bigTrayMenuItem;

    public RiLiApplicationContext()
    {
        // Load Settings
        _settings = AppSettings.Load();

        // Create Main Form (but don't show it yet)
        _mainForm = new MainForm();

        // Create Big Tray Form
        _bigTrayForm = new BigTrayForm(_settings);
        _bigTrayForm.RequestShowCalendar += (s, e) => ShowCalendar();

        if (_settings.EnableBigTray)
        {
            _bigTrayForm.Show();
            _bigTrayForm.Reposition();
        }

        // Initialize NotifyIcon
        _notifyIcon = new NotifyIcon
        {
            Icon = LoadIcon(),
            Visible = true,
            Text = "RiLi 日历"
        };

        // Event Handlers
        _notifyIcon.MouseClick += NotifyIcon_MouseClick;
        
        // Context Menu
        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("显示日历", null, (s, e) => ShowCalendar());
        
        // Big Tray Settings Submenu
        _bigTrayMenuItem = new ToolStripMenuItem("大托盘模式");
        _bigTrayMenuItem.CheckOnClick = true;
        _bigTrayMenuItem.Checked = _settings.EnableBigTray;
        _bigTrayMenuItem.Click += (s, e) => ToggleBigTray();
        
        contextMenu.Items.Add(_bigTrayMenuItem);
        contextMenu.Items.Add("重置大托盘位置", null, (s, e) => ResetBigTrayPosition());
        
        contextMenu.Items.Add("-"); // Separator
        contextMenu.Items.Add("退出", null, (s, e) => ExitApp());
        _notifyIcon.ContextMenuStrip = contextMenu;

        // Show calendar on startup (optional, user preference)
        // Let's show it so user knows it's running
        ShowCalendar();
    }

    private void ToggleBigTray()
    {
        _settings.EnableBigTray = _bigTrayMenuItem.Checked;
        if (_settings.EnableBigTray)
        {
            _bigTrayForm.Show();
            _bigTrayForm.Reposition();
        }
        else
        {
            _bigTrayForm.SafeHide();
        }
        _settings.Save();
    }

    private void ResetBigTrayPosition()
    {
        _settings.BigTrayX = -1;
        _settings.BigTrayY = -1;
        _settings.Save();
        
        if (_bigTrayForm.Visible)
        {
            _bigTrayForm.Reposition();
        }
    }

    // Removed old SetBigTrayPosition and UpdatePositionMenuCheckState as we support free movement now


    private Icon LoadIcon()
    {
        try
        {
            // Try to load from embedded resource
            var assembly = Assembly.GetExecutingAssembly();
            // Resource name format: DefaultNamespace.Folder.Filename
            // Since app.ico is in project root, it should be RiLi.app.ico
            using var stream = assembly.GetManifestResourceStream("RiLi.app.ico");
            if (stream != null)
            {
                return new Icon(stream);
            }
        }
        catch (Exception ex)
        {
            // Fallback gracefully
            System.Diagnostics.Debug.WriteLine($"Failed to load icon: {ex.Message}");
        }
        
        // Fallback to System Icon if custom icon is missing
        return SystemIcons.Application; 
    }

    private void NotifyIcon_MouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ToggleCalendar();
        }
    }

    private void ToggleCalendar()
    {
        if (_mainForm.Visible)
        {
            _mainForm.Hide();
        }
        else
        {
            ShowCalendar();
        }
    }

    private void ShowCalendar()
    {
        // Call ShowAsPopup to position it correctly at bottom-right
        _mainForm.ShowAsPopup();
        _mainForm.Activate();
    }

    private void ExitApp()
    {
        _notifyIcon.Visible = false;
        _mainForm.Dispose();
        _bigTrayForm.Dispose();
        Application.Exit();
    }
}
