using WinClick.Native;
using Windows.System;

namespace WinClick.Services;

public sealed class HotKeyService : IDisposable
{
    private readonly object _syncRoot = new();
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private VirtualKey _hotKey = VirtualKey.F6;
    private bool _wasPressed;

    public event EventHandler? Pressed;

    public HotKeyService()
    {
        _ = RunAsync(_cancellationTokenSource.Token);
    }

    public void SetHotKey(VirtualKey hotKey)
    {
        lock (_syncRoot)
        {
            _hotKey = hotKey;
            _wasPressed = false;
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource.Cancel();
        _cancellationTokenSource.Dispose();
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                VirtualKey hotKey;
                bool wasPressed;

                lock (_syncRoot)
                {
                    hotKey = _hotKey;
                    wasPressed = _wasPressed;
                }

                bool isPressed = NativeKeyboard.IsKeyDown(hotKey);
                if (isPressed && !wasPressed)
                {
                    Pressed?.Invoke(this, EventArgs.Empty);
                }

                lock (_syncRoot)
                {
                    _wasPressed = isPressed;
                }

                await Task.Delay(40, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
