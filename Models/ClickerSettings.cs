namespace WinClick.Models;

public sealed class ClickerSettings
{
    public const int MinimumIntervalMilliseconds = 10;

    private int _intervalMilliseconds = 100;
    private int _startDelayMilliseconds = 1200;
    private int _randomJitterMilliseconds;
    private int _maxClicks;
    private int _clicksPerTick = 1;

    public int IntervalMilliseconds
    {
        get => _intervalMilliseconds;
        set => _intervalMilliseconds = Math.Max(MinimumIntervalMilliseconds, value);
    }

    public int StartDelayMilliseconds
    {
        get => _startDelayMilliseconds;
        set => _startDelayMilliseconds = Math.Max(0, value);
    }

    public int RandomJitterMilliseconds
    {
        get => _randomJitterMilliseconds;
        set => _randomJitterMilliseconds = Math.Max(0, value);
    }

    public int MaxClicks
    {
        get => _maxClicks;
        set => _maxClicks = Math.Max(0, value);
    }

    public int ClicksPerTick
    {
        get => _clicksPerTick;
        set => _clicksPerTick = Math.Clamp(value, 1, 2);
    }

    public MouseButton MouseButton { get; set; } = MouseButton.Left;
}
