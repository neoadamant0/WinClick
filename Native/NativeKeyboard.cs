using System.Runtime.InteropServices;
using Windows.System;

namespace WinClick.Native;

public static class NativeKeyboard
{
    public static bool IsKeyDown(VirtualKey key)
    {
        return (GetAsyncKeyState((int)key) & 0x8000) != 0;
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
}
