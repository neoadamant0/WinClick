using System.Runtime.InteropServices;

namespace WinClick.Services;

public sealed class TrayIconService : IDisposable
{
    public const uint CallbackMessage = 0x8001;

    private const uint NIM_ADD = 0x00000000;
    private const uint NIM_MODIFY = 0x00000001;
    private const uint NIM_DELETE = 0x00000002;
    private const uint NIF_MESSAGE = 0x00000001;
    private const uint NIF_ICON = 0x00000002;
    private const uint NIF_TIP = 0x00000004;
    private const uint WM_LBUTTONDBLCLK = 0x0203;
    private const uint WM_RBUTTONUP = 0x0205;
    private const uint WM_NULL = 0x0000;
    private const uint IMAGE_ICON = 1;
    private const uint LR_LOADFROMFILE = 0x00000010;
    private const uint MF_STRING = 0x00000000;
    private const uint TPM_RETURNCMD = 0x0100;
    private const uint TPM_NONOTIFY = 0x0080;
    private const uint TPM_RIGHTBUTTON = 0x0002;
    private const int CommandShow = 1001;
    private const int CommandStartStop = 1002;
    private const int CommandExit = 1003;

    private readonly nint _windowHandle;
    private readonly LocalizationService _text;
    private readonly nint _iconHandle;
    private readonly bool _ownsIcon;
    private bool _isDisposed;

    public event EventHandler? ShowRequested;
    public event EventHandler? StartStopRequested;
    public event EventHandler? ExitRequested;

    public TrayIconService(nint windowHandle, LocalizationService text)
    {
        _windowHandle = windowHandle;
        _text = text;
        (_iconHandle, _ownsIcon) = LoadIconHandle();
        AddOrUpdate(NIM_ADD, "WinClick");
    }

    public void HandleWindowMessage(uint message)
    {
        if (message == WM_LBUTTONDBLCLK)
        {
            ShowRequested?.Invoke(this, EventArgs.Empty);
        }
        else if (message == WM_RBUTTONUP)
        {
            ShowMenu();
        }
    }

    public void SetRunning(bool isRunning)
    {
        AddOrUpdate(NIM_MODIFY, isRunning ? "WinClick - running" : "WinClick");
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        AddOrUpdate(NIM_DELETE, string.Empty);

        if (_ownsIcon && _iconHandle != nint.Zero)
        {
            _ = DestroyIcon(_iconHandle);
        }
    }

    private void AddOrUpdate(uint message, string tip)
    {
        var data = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = _windowHandle,
            uID = 1,
            uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage = CallbackMessage,
            hIcon = _iconHandle,
            szTip = tip
        };

        _ = Shell_NotifyIcon(message, ref data);
    }

    private void ShowMenu()
    {
        nint menuHandle = CreatePopupMenu();
        if (menuHandle == nint.Zero)
        {
            return;
        }

        _ = AppendMenu(menuHandle, MF_STRING, CommandShow, _text.TrayShow);
        _ = AppendMenu(menuHandle, MF_STRING, CommandStartStop, _text.TrayStartStop);
        _ = AppendMenu(menuHandle, MF_STRING, CommandExit, _text.TrayExit);

        _ = GetCursorPos(out POINT point);
        _ = SetForegroundWindow(_windowHandle);

        int command = TrackPopupMenu(
            menuHandle,
            TPM_RETURNCMD | TPM_NONOTIFY | TPM_RIGHTBUTTON,
            point.X,
            point.Y,
            0,
            _windowHandle,
            nint.Zero);

        _ = DestroyMenu(menuHandle);
        _ = PostMessage(_windowHandle, WM_NULL, nint.Zero, nint.Zero);

        switch (command)
        {
            case CommandShow:
                ShowRequested?.Invoke(this, EventArgs.Empty);
                break;
            case CommandStartStop:
                StartStopRequested?.Invoke(this, EventArgs.Empty);
                break;
            case CommandExit:
                ExitRequested?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    private static (nint IconHandle, bool OwnsIcon) LoadIconHandle()
    {
        string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico");
        if (File.Exists(iconPath))
        {
            nint iconHandle = LoadImage(nint.Zero, iconPath, IMAGE_ICON, 16, 16, LR_LOADFROMFILE);
            if (iconHandle != nint.Zero)
            {
                return (iconHandle, true);
            }
        }

        return (LoadIcon(nint.Zero, new IntPtr(32512)), false);
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(uint dwMessage, ref NOTIFYICONDATA lpData);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern nint LoadImage(nint hInst, string name, uint type, int cx, int cy, uint fuLoad);

    [DllImport("user32.dll")]
    private static extern nint LoadIcon(nint hInstance, IntPtr lpIconName);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(nint hIcon);

    [DllImport("user32.dll")]
    private static extern nint CreatePopupMenu();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool AppendMenu(nint hMenu, uint uFlags, int uIDNewItem, string lpNewItem);

    [DllImport("user32.dll")]
    private static extern bool DestroyMenu(nint hMenu);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(nint hWnd);

    [DllImport("user32.dll")]
    private static extern bool PostMessage(nint hWnd, uint msg, nint wParam, nint lParam);

    [DllImport("user32.dll")]
    private static extern int TrackPopupMenu(nint hMenu, uint uFlags, int x, int y, int nReserved, nint hWnd, nint prcRect);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NOTIFYICONDATA
    {
        public int cbSize;
        public nint hWnd;
        public uint uID;
        public uint uFlags;
        public uint uCallbackMessage;
        public nint hIcon;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }
}
