using System;
using System.Runtime.InteropServices;
using System.Drawing;

namespace RiLi;

public static class TaskbarHelper
{
    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string? windowTitle);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;

        public int Width => Right - Left;
        public int Height => Bottom - Top;
    }

    public static IntPtr GetTaskbarHandle()
    {
        return FindWindow("Shell_TrayWnd", null);
    }

    public static IntPtr GetTrayNotifyWndHandle(IntPtr taskbarHandle)
    {
        // Structure: Shell_TrayWnd -> TrayNotifyWnd
        IntPtr trayNotify = FindWindowEx(taskbarHandle, IntPtr.Zero, "TrayNotifyWnd", null);
        return trayNotify;
    }
    
    // Fallback for Windows 11 or complex setups where ReBar is involved
    public static IntPtr GetReBarWindowHandle(IntPtr taskbarHandle)
    {
         return FindWindowEx(taskbarHandle, IntPtr.Zero, "ReBarWindow32", null);
    }
}
