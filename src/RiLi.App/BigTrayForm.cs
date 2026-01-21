using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RiLi;

public class BigTrayForm : Form
{
    private readonly Label _timeLabel;
    private readonly Label _dateLabel;
    private readonly System.Windows.Forms.Timer _timer;
    private readonly System.Windows.Forms.Timer _positionCheckTimer;
    
    // Dragging state
    private bool _isDragging = false;
    private Point _dragStartPoint;
    private Point _formStartPoint;
    private readonly AppSettings _settings;
    private bool _allowHide = false;

    // Event for clicking
    public event EventHandler? RequestShowCalendar;

    // P/Invoke for SWP_NOACTIVATE
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_SHOWWINDOW = 0x0040;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            // WS_EX_TOOLWINDOW: Prevent being hidden by "Show Desktop" (Win+D)
            cp.ExStyle |= 0x00000080;
            // WS_EX_NOACTIVATE: Prevent focus stealing at creation/show
            cp.ExStyle |= 0x08000000;
            return cp;
        }
    }

    protected override void SetVisibleCore(bool value)
    {
        if (!value && !_allowHide)
        {
            // Block external hide/minimize requests to keep BigTray always visible
            value = true;
        }
        base.SetVisibleCore(value);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (WindowState == FormWindowState.Minimized && !_allowHide)
        {
            // Cancel unintended minimize operations
            WindowState = FormWindowState.Normal;
        }
    }

    public BigTrayForm(AppSettings settings)
    {
        _settings = settings;

        this.FormBorderStyle = FormBorderStyle.None;
        this.ShowInTaskbar = false;
        
        // Use White background to create a "White Halo" anti-aliasing effect
        // This solves the "Green Stroke" issue requested by user
        this.BackColor = Color.White; 
        this.TransparencyKey = Color.White;
        
        this.Size = new Size(130, 40);
        this.StartPosition = FormStartPosition.Manual;

        // Container panel to handle layout and events
        var container = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        this.Controls.Add(container);

        // Time Label (Top)
        _timeLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 22,
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.BottomCenter,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Text = DateTime.Now.ToString("HH:mm"),
            BackColor = Color.Transparent
        };
        
        // Date Label (Bottom)
        _dateLabel = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.TopCenter,
            Font = new Font("Segoe UI", 8, FontStyle.Regular),
            Text = DateTime.Now.ToString("yyyy/M/d"),
            BackColor = Color.Transparent
        };

        container.Controls.Add(_dateLabel);
        container.Controls.Add(_timeLabel);

        // Bind Drag/Click Events to all controls
        BindEvents(this);
        BindEvents(container);
        BindEvents(_timeLabel);
        BindEvents(_dateLabel);

        _timer = new System.Windows.Forms.Timer { Interval = 1000 };
        _timer.Tick += (s, e) => UpdateTime();
        _timer.Start();

        // Timer to ensure we stay TopMost WITHOUT stealing focus
        // Increased frequency to fight against Taskbar interactions
        _positionCheckTimer = new System.Windows.Forms.Timer { Interval = 200 };
        _positionCheckTimer.Tick += (s, e) => {
            // Use SetWindowPos to enforce TopMost without activating the window
            // Added SWP_SHOWWINDOW to ensure it stays visible
            SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
            
            // Don't auto-reposition if we have custom coords, unless off-screen
            EnsureVisible();
        };
        _positionCheckTimer.Start();
    }

    private void BindEvents(Control control)
    {
        control.MouseDown += OnMouseDown;
        control.MouseMove += OnMouseMove;
        control.MouseUp += OnMouseUp;
    }

    private void OnMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isDragging = false;
            _dragStartPoint = Cursor.Position;
            _formStartPoint = this.Location;
        }
    }

    private void OnMouseMove(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            var currentPos = Cursor.Position;
            int dx = currentPos.X - _dragStartPoint.X;
            int dy = currentPos.Y - _dragStartPoint.Y;

            // Threshold to consider it a drag
            if (!_isDragging && (Math.Abs(dx) > 3 || Math.Abs(dy) > 3))
            {
                _isDragging = true;
            }

            if (_isDragging)
            {
                this.Location = new Point(_formStartPoint.X + dx, _formStartPoint.Y + dy);
            }
        }
    }

    private void OnMouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            if (_isDragging)
            {
                // Save new position
                _settings.BigTrayX = this.Location.X;
                _settings.BigTrayY = this.Location.Y;
                _settings.Save();
            }
            else
            {
                // It was a click
                RequestShowCalendar?.Invoke(this, EventArgs.Empty);
            }
            _isDragging = false;
        }
    }

    private void UpdateTime()
    {
        _timeLabel.Text = DateTime.Now.ToString("HH:mm");
        _dateLabel.Text = DateTime.Now.ToString("yyyy/M/d");
    }

    public void Reposition()
    {
        // If we have saved coords, use them
        if (_settings.BigTrayX != -1 && _settings.BigTrayY != -1)
        {
            this.Location = new Point(_settings.BigTrayX, _settings.BigTrayY);
            return;
        }

        // Default logic (First run)
        var primaryScreen = Screen.PrimaryScreen;
        if (primaryScreen == null) return;

        var screen = primaryScreen.Bounds;
        var workArea = primaryScreen.WorkingArea;
        int taskbarHeight = screen.Height - workArea.Height;
        if (taskbarHeight <= 0) taskbarHeight = 48; 

        int yOffset = (taskbarHeight - this.Height) / 2;
        if (yOffset < 0) yOffset = 0;
        int y = screen.Height - taskbarHeight + yOffset;
        
        // Default to Right side
        int x = screen.Width - this.Width - 160; 

        this.Location = new Point(x, y);
        
        // Save default initial position so it doesn't jump around
        _settings.BigTrayX = x;
        _settings.BigTrayY = y;
        _settings.Save();
    }

    public void SafeHide()
    {
        _allowHide = true;
        try
        {
            Hide();
        }
        finally
        {
            _allowHide = false;
        }
    }

    private void EnsureVisible()
    {
        // Simple check to make sure it's not completely off-screen
        var screen = Screen.FromControl(this).Bounds;
        if (!screen.IntersectsWith(this.Bounds))
        {
            Reposition(); // Reset to default if lost
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Reposition();
    }
}
