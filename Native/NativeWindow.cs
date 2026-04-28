using System.Runtime.InteropServices;

namespace WinClick.Native;

public static class NativeWindow
{
    private const int SW_RESTORE = 9;

    public static bool IsCursorOverCurrentProcessWindow()
    {
        if (!GetCursorPos(out POINT point))
        {
            return false;
        }

        nint windowHandle = WindowFromPoint(point);
        if (windowHandle == nint.Zero)
        {
            return false;
        }

        nint rootWindowHandle = GetAncestor(windowHandle, GetAncestorFlags.Root);
        if (rootWindowHandle != nint.Zero)
        {
            windowHandle = rootWindowHandle;
        }

        _ = GetWindowThreadProcessId(windowHandle, out uint processId);
        return processId == Environment.ProcessId;
    }

    public static void ShowAndActivate(nint windowHandle)
    {
        if (windowHandle == nint.Zero)
        {
            return;
        }

        _ = ShowWindow(windowHandle, SW_RESTORE);
        _ = SetForegroundWindow(windowHandle);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll")]
    private static extern nint WindowFromPoint(POINT point);

    [DllImport("user32.dll")]
    private static extern nint GetAncestor(nint hwnd, GetAncestorFlags gaFlags);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(nint hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(nint hWnd);

    private enum GetAncestorFlags : uint
    {
        Root = 2
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }
}
