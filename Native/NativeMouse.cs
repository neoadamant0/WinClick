using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WinClick.Native;

public static class NativeMouse
{
    public static void LeftClick()
    {
        SendMouseClick(MouseEventFlags.LeftDown, MouseEventFlags.LeftUp);
    }

    public static void RightClick()
    {
        SendMouseClick(MouseEventFlags.RightDown, MouseEventFlags.RightUp);
    }

    private static void SendMouseClick(MouseEventFlags downFlag, MouseEventFlags upFlag)
    {
        var inputs = new[]
        {
            CreateMouseInput(downFlag),
            CreateMouseInput(upFlag)
        };

        uint sent = SendInput((uint)inputs.Length, inputs, INPUT.Size);
        if (sent != inputs.Length)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }

    private static INPUT CreateMouseInput(MouseEventFlags flags)
    {
        return new INPUT
        {
            Type = InputType.Mouse,
            Data = new InputUnion
            {
                Mouse = new MOUSEINPUT
                {
                    Flags = flags
                }
            }
        };
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint cInputs, INPUT[] pInputs, int cbSize);

    private enum InputType : uint
    {
        Mouse = 0
    }

    [Flags]
    private enum MouseEventFlags : uint
    {
        LeftDown = 0x0002,
        LeftUp = 0x0004,
        RightDown = 0x0008,
        RightUp = 0x0010
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public static readonly int Size = Marshal.SizeOf<INPUT>();

        public InputType Type;
        public InputUnion Data;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public MOUSEINPUT Mouse;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int Dx;
        public int Dy;
        public uint MouseData;
        public MouseEventFlags Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }
}
