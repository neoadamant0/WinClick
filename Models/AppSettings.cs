namespace WinClick.Models;

public sealed class AppSettings
{
    public int IntervalMilliseconds { get; set; } = 100;
    public int MouseButtonIndex { get; set; }
    public int ClickModeIndex { get; set; }
    public int HotKeyIndex { get; set; }
    public int StartDelayMilliseconds { get; set; } = 1200;
    public int RandomJitterMilliseconds { get; set; }
    public int MaxClicks { get; set; }
    public bool AlwaysOnTop { get; set; }
}
