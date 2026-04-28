using WinClick.Models;
using WinClick.Native;

namespace WinClick.Services;

public sealed class ClickerService
{
    private readonly object _syncRoot = new();
    private CancellationTokenSource? _cancellationTokenSource;
    private Task? _clickerTask;
    private int _clickCount;

    public event EventHandler? Clicked;
    public event EventHandler? ClickBlocked;
    public event EventHandler? Completed;
    public event EventHandler<Exception>? Failed;

    public Func<bool>? CanClick { get; set; }

    public bool IsRunning
    {
        get
        {
            lock (_syncRoot)
            {
                return _cancellationTokenSource is not null;
            }
        }
    }

    public int ClickCount => Volatile.Read(ref _clickCount);

    public void ResetClickCount()
    {
        Interlocked.Exchange(ref _clickCount, 0);
    }

    public void Start(ClickerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        lock (_syncRoot)
        {
            if (_cancellationTokenSource is not null)
            {
                return;
            }

            _clickCount = 0;
            _cancellationTokenSource = new CancellationTokenSource();
            _clickerTask = RunClickerAsync(settings, _cancellationTokenSource.Token);
        }
    }

    public void Stop()
    {
        CancellationTokenSource? cancellationTokenSource;

        lock (_syncRoot)
        {
            cancellationTokenSource = _cancellationTokenSource;
            _cancellationTokenSource = null;
        }

        cancellationTokenSource?.Cancel();
        cancellationTokenSource?.Dispose();
    }

    private async Task RunClickerAsync(ClickerSettings settings, CancellationToken cancellationToken)
    {
        try
        {
            if (settings.StartDelayMilliseconds > 0)
            {
                await Task.Delay(settings.StartDelayMilliseconds, cancellationToken);
            }

            while (!cancellationToken.IsCancellationRequested)
            {
                if (CanClick?.Invoke() == false)
                {
                    ClickBlocked?.Invoke(this, EventArgs.Empty);
                    await Task.Delay(settings.IntervalMilliseconds, cancellationToken);
                    continue;
                }

                for (int clickIndex = 0; clickIndex < settings.ClicksPerTick; clickIndex++)
                {
                    if (settings.MaxClicks > 0 && ClickCount >= settings.MaxClicks)
                    {
                        ClearRunningState();
                        Completed?.Invoke(this, EventArgs.Empty);
                        return;
                    }

                    Click(settings.MouseButton);
                    Interlocked.Increment(ref _clickCount);
                    Clicked?.Invoke(this, EventArgs.Empty);
                }

                await Task.Delay(GetNextDelay(settings), cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ClearRunningState();
            Failed?.Invoke(this, ex);
        }
    }

    private static int GetNextDelay(ClickerSettings settings)
    {
        if (settings.RandomJitterMilliseconds == 0)
        {
            return settings.IntervalMilliseconds;
        }

        int offset = Random.Shared.Next(
            -settings.RandomJitterMilliseconds,
            settings.RandomJitterMilliseconds + 1);

        return Math.Max(
            ClickerSettings.MinimumIntervalMilliseconds,
            settings.IntervalMilliseconds + offset);
    }

    private void ClearRunningState()
    {
        lock (_syncRoot)
        {
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }

    private static void Click(MouseButton mouseButton)
    {
        switch (mouseButton)
        {
            case MouseButton.Left:
                NativeMouse.LeftClick();
                break;
            case MouseButton.Right:
                NativeMouse.RightClick();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mouseButton), mouseButton, null);
        }
    }
}
