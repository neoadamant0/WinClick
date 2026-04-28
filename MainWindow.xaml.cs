using WinClick.Models;
using WinClick.Native;
using WinClick.Services;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Runtime.InteropServices;
using Windows.Graphics;
using Windows.System;
using Windows.UI.ViewManagement;
using WinRT.Interop;

namespace WinClick;

public sealed partial class MainWindow : Window
{
    private const int MinimumWindowWidth = 430;
    private const int MinimumWindowHeight = 420;
    private const int CompactButtonsWidth = 430;

    private readonly ClickerService _clickerService = new();
    private readonly HotKeyService _hotKeyService = new();
    private readonly LocalizationService _text = new();
    private readonly SettingsService _settingsService = new();
    private readonly SUBCLASSPROC _windowSubclassProc;
    private AppWindow? _appWindow;
    private TrayIconService? _trayIconService;
    private VirtualKey _hotKey = VirtualKey.F6;
    private nint _windowHandle;
    private bool _isInitializing = true;
    private bool _isLoadingSettings;

    public MainWindow()
    {
        InitializeComponent();
        Title = "WinClick";
        SystemBackdrop = new DesktopAcrylicBackdrop();
        _windowSubclassProc = WindowSubclassProc;

        ConfigureWindow();
        ApplySystemColors();
        ApplyLocalization();
        LoadSettings();
        ConfigureTrayIcon();
        _isInitializing = false;

        _clickerService.CanClick = CanClick;
        _clickerService.Clicked += ClickerService_Clicked;
        _clickerService.ClickBlocked += ClickerService_ClickBlocked;
        _clickerService.Completed += ClickerService_Completed;
        _clickerService.Failed += ClickerService_Failed;
        _hotKeyService.Pressed += HotKeyService_Pressed;
        Closed += MainWindow_Closed;
    }

    private void ConfigureWindow()
    {
        _windowHandle = WindowNative.GetWindowHandle(this);
        WindowId windowId = Win32Interop.GetWindowIdFromWindow(_windowHandle);
        _appWindow = AppWindow.GetFromWindowId(windowId);

        _appWindow.Resize(new SizeInt32(560, 620));
        string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico");
        if (File.Exists(iconPath))
        {
            _appWindow.SetIcon(iconPath);
        }

        _appWindow.TitleBar.BackgroundColor = Windows.UI.Color.FromArgb(255, 24, 26, 29);
        _appWindow.TitleBar.InactiveBackgroundColor = Windows.UI.Color.FromArgb(255, 24, 26, 29);
        _appWindow.TitleBar.ButtonBackgroundColor = Windows.UI.Color.FromArgb(255, 24, 26, 29);
        _appWindow.TitleBar.ButtonInactiveBackgroundColor = Windows.UI.Color.FromArgb(255, 24, 26, 29);
        _appWindow.TitleBar.ButtonHoverBackgroundColor = Windows.UI.Color.FromArgb(255, 45, 45, 48);
        _appWindow.TitleBar.ButtonPressedBackgroundColor = Windows.UI.Color.FromArgb(255, 62, 62, 66);
        _appWindow.TitleBar.ButtonForegroundColor = Colors.White;
        _appWindow.TitleBar.ButtonInactiveForegroundColor = Windows.UI.Color.FromArgb(160, 255, 255, 255);

        _ = SetWindowSubclass(_windowHandle, _windowSubclassProc, UIntPtr.Zero, UIntPtr.Zero);
    }

    private void ApplySystemColors()
    {
        var uiSettings = new UISettings();
        Windows.UI.Color accentColor = uiSettings.GetColorValue(UIColorType.Accent);
        StartStopButton.Background = new SolidColorBrush(accentColor);
    }

    private void ApplyLocalization()
    {
        SettingsTitleTextBlock.Text = _text.Settings;
        IntervalLabelTextBlock.Text = _text.Interval;
        MouseButtonLabelTextBlock.Text = _text.MouseButton;
        ClickModeLabelTextBlock.Text = _text.ClickMode;
        HotKeyLabelTextBlock.Text = _text.HotKey;
        RunOptionsTitleTextBlock.Text = _text.RunOptions;
        StartDelayLabelTextBlock.Text = _text.StartDelay;
        JitterLabelTextBlock.Text = _text.Jitter;
        StopAfterLabelTextBlock.Text = _text.StopAfter;
        AlwaysOnTopCheckBox.Content = _text.AlwaysOnTop;
        StatusTitleTextBlock.Text = _text.StatusTitle;
        StatusLabelTextBlock.Text = _text.StatusLabel;
        ClicksLabelTextBlock.Text = _text.ClicksLabel;
        RunOptionsHelpTitleTextBlock.Text = _text.RunOptionsHelpTitle;
        StartDelayHelpTextBlock.Text = _text.StartDelayHelp;
        JitterHelpTextBlock.Text = _text.JitterHelp;
        StopAfterHelpTextBlock.Text = _text.StopAfterHelp;
        AlwaysOnTopHelpTextBlock.Text = _text.AlwaysOnTopHelp;
        StartStopButtonText.Text = _text.Start;
        ResetButtonText.Text = _text.Reset;
        StatusValueTextBlock.Text = _text.Stopped;
        HotKeyHintTextBlock.Text = _text.StartStopHint(GetHotKeyDisplayName(_hotKey));
        MaxClicksNumberBox.PlaceholderText = _text.UnlimitedPlaceholder;

        LeftMouseButtonItem.Content = _text.Left;
        RightMouseButtonItem.Content = _text.Right;
        SingleClickModeItem.Content = _text.Single;
        DoubleClickModeItem.Content = _text.Double;

        ToolTipService.SetToolTip(RunOptionsHelpButton, _text.RunOptionsHelpToolTip);
        ToolTipService.SetToolTip(StartDelayNumberBox, _text.StartDelayToolTip);
        ToolTipService.SetToolTip(JitterNumberBox, _text.JitterToolTip);
        ToolTipService.SetToolTip(MaxClicksNumberBox, _text.StopAfterToolTip);
        ToolTipService.SetToolTip(AlwaysOnTopCheckBox, _text.AlwaysOnTopToolTip);
    }

    private void LoadSettings()
    {
        _isLoadingSettings = true;
        AppSettings settings = _settingsService.Load();

        try
        {
            IntervalNumberBox.Value = Math.Max(ClickerSettings.MinimumIntervalMilliseconds, settings.IntervalMilliseconds);
            MouseButtonComboBox.SelectedIndex = ClampIndex(settings.MouseButtonIndex, MouseButtonComboBox.Items.Count);
            ClickModeComboBox.SelectedIndex = ClampIndex(settings.ClickModeIndex, ClickModeComboBox.Items.Count);
            HotKeyComboBox.SelectedIndex = ClampIndex(settings.HotKeyIndex, HotKeyComboBox.Items.Count);
            StartDelayNumberBox.Value = Math.Max(0, settings.StartDelayMilliseconds);
            JitterNumberBox.Value = Math.Max(0, settings.RandomJitterMilliseconds);
            MaxClicksNumberBox.Value = Math.Max(0, settings.MaxClicks);
            AlwaysOnTopCheckBox.IsChecked = settings.AlwaysOnTop;

            _hotKey = GetSelectedHotKey();
            _hotKeyService.SetHotKey(_hotKey);
            HotKeyHintTextBlock.Text = _text.StartStopHint(GetHotKeyDisplayName(_hotKey));
        }
        finally
        {
            _isLoadingSettings = false;
        }
    }

    private void SaveSettings()
    {
        _settingsService.Save(new AppSettings
        {
            IntervalMilliseconds = ReadNumberBox(IntervalNumberBox, ClickerSettings.MinimumIntervalMilliseconds),
            MouseButtonIndex = MouseButtonComboBox.SelectedIndex,
            ClickModeIndex = ClickModeComboBox.SelectedIndex,
            HotKeyIndex = HotKeyComboBox.SelectedIndex,
            StartDelayMilliseconds = ReadNumberBox(StartDelayNumberBox, 0),
            RandomJitterMilliseconds = ReadNumberBox(JitterNumberBox, 0),
            MaxClicks = ReadNumberBox(MaxClicksNumberBox, 0),
            AlwaysOnTop = AlwaysOnTopCheckBox.IsChecked == true
        });
    }

    private static int ClampIndex(int index, int itemCount)
    {
        if (itemCount <= 0)
        {
            return -1;
        }

        return Math.Clamp(index, 0, itemCount - 1);
    }

    private void ConfigureTrayIcon()
    {
        _trayIconService = new TrayIconService(_windowHandle, _text);
        _trayIconService.ShowRequested += TrayIconService_ShowRequested;
        _trayIconService.StartStopRequested += TrayIconService_StartStopRequested;
        _trayIconService.ExitRequested += TrayIconService_ExitRequested;
    }

    private void RootGrid_Loaded(object sender, RoutedEventArgs e)
    {
        RootGrid.Focus(FocusState.Programmatic);
        UpdateResponsiveLayout();
        UpdateAlwaysOnTop();
    }

    private void RootGrid_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateResponsiveLayout();
    }

    private void UpdateResponsiveLayout()
    {
        bool compactButtons = RootGrid.ActualWidth < CompactButtonsWidth;

        if (compactButtons)
        {
            Grid.SetColumn(StartStopButton, 0);
            Grid.SetColumnSpan(StartStopButton, 2);
            Grid.SetRow(StartStopButton, 0);
            Grid.SetColumn(ResetButton, 0);
            Grid.SetColumnSpan(ResetButton, 2);
            Grid.SetRow(ResetButton, 1);
        }
        else
        {
            Grid.SetColumn(StartStopButton, 0);
            Grid.SetColumnSpan(StartStopButton, 1);
            Grid.SetRow(StartStopButton, 0);
            Grid.SetColumn(ResetButton, 1);
            Grid.SetColumnSpan(ResetButton, 1);
            Grid.SetRow(ResetButton, 0);
        }
    }

    private void HotKeyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _hotKey = GetSelectedHotKey();
        _hotKeyService.SetHotKey(_hotKey);

        if (HotKeyHintTextBlock is not null)
        {
            HotKeyHintTextBlock.Text = _text.StartStopHint(GetHotKeyDisplayName(_hotKey));
        }

        SaveSettingsIfReady();
        RootGrid?.Focus(FocusState.Programmatic);
    }

    private void AlwaysOnTopCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        UpdateAlwaysOnTop();
        SaveSettingsIfReady();
        RootGrid.Focus(FocusState.Programmatic);
    }

    private void UpdateAlwaysOnTop()
    {
        if (_appWindow?.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = AlwaysOnTopCheckBox.IsChecked == true;
        }
    }

    private void HotKeyService_Pressed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(ToggleClicker);
    }

    private void TrayIconService_ShowRequested(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() => NativeWindow.ShowAndActivate(_windowHandle));
    }

    private void TrayIconService_StartStopRequested(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(ToggleClicker);
    }

    private void TrayIconService_ExitRequested(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            Close();
        });
    }

    private void StartStopButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleClicker();
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        _clickerService.ResetClickCount();
        UpdateClickCount();
        RootGrid.Focus(FocusState.Programmatic);
    }

    private void SaveSettingsIfReady()
    {
        if (!_isInitializing && !_isLoadingSettings)
        {
            SaveSettings();
        }
    }

    private void ToggleClicker()
    {
        if (_clickerService.IsRunning)
        {
            StopClicker();
        }
        else
        {
            StartClicker();
        }

        RootGrid.Focus(FocusState.Programmatic);
    }

    private void StartClicker()
    {
        ClickerSettings settings = ReadSettings();

        try
        {
            _clickerService.Start(settings);
            SaveSettings();
            StatusValueTextBlock.Text = settings.StartDelayMilliseconds > 0
                ? _text.WaitStatus(settings.StartDelayMilliseconds)
                : _text.MoveCursorStatus(GetHotKeyDisplayName(_hotKey));
            StartStopButton.IsEnabled = false;
            StartStopButtonText.Text = _text.Running;
            StartStopIcon.Glyph = "\uE71A";
            _trayIconService?.SetRunning(true);
            UpdateClickCount();
        }
        catch (Exception ex)
        {
            ApplyStoppedVisual();
            StatusValueTextBlock.Text = _text.ErrorStatus(ex.Message);
        }
    }

    private void StopClicker()
    {
        _clickerService.Stop();
        ApplyStoppedVisual();
        StatusValueTextBlock.Text = _text.Stopped;
    }

    private void ApplyStoppedVisual()
    {
        StartStopButton.IsEnabled = true;
        StartStopButtonText.Text = _text.Start;
        StartStopIcon.Glyph = "\uE768";
        _trayIconService?.SetRunning(false);
    }

    private ClickerSettings ReadSettings()
    {
        int intervalMilliseconds = ReadNumberBox(IntervalNumberBox, ClickerSettings.MinimumIntervalMilliseconds);
        if (intervalMilliseconds < ClickerSettings.MinimumIntervalMilliseconds)
        {
            intervalMilliseconds = ClickerSettings.MinimumIntervalMilliseconds;
            IntervalNumberBox.Value = intervalMilliseconds;
        }

        return new ClickerSettings
        {
            IntervalMilliseconds = intervalMilliseconds,
            MouseButton = GetSelectedMouseButton(),
            ClicksPerTick = ClickModeComboBox.SelectedIndex == 1 ? 2 : 1,
            StartDelayMilliseconds = ReadNumberBox(StartDelayNumberBox, 0),
            RandomJitterMilliseconds = ReadNumberBox(JitterNumberBox, 0),
            MaxClicks = ReadNumberBox(MaxClicksNumberBox, 0)
        };
    }

    private static int ReadNumberBox(NumberBox numberBox, int fallbackValue)
    {
        if (double.IsNaN(numberBox.Value))
        {
            numberBox.Value = fallbackValue;
            return fallbackValue;
        }

        int value = Math.Max(0, (int)Math.Round(numberBox.Value));
        numberBox.Value = value;
        return value;
    }

    private MouseButton GetSelectedMouseButton()
    {
        return MouseButtonComboBox.SelectedIndex == 1
            ? MouseButton.Right
            : MouseButton.Left;
    }

    private VirtualKey GetSelectedHotKey()
    {
        return HotKeyComboBox.SelectedIndex switch
        {
            1 => VirtualKey.F7,
            2 => VirtualKey.F8,
            3 => VirtualKey.F9,
            4 => VirtualKey.F10,
            5 => VirtualKey.F11,
            6 => VirtualKey.F12,
            7 => VirtualKey.Pause,
            8 => VirtualKey.Insert,
            9 => VirtualKey.Home,
            _ => VirtualKey.F6
        };
    }

    private static string GetHotKeyDisplayName(VirtualKey hotKey)
    {
        return hotKey.ToString();
    }

    private void ClickerService_Clicked(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            StatusValueTextBlock.Text = _text.RunningStatus(GetHotKeyDisplayName(_hotKey));
            UpdateClickCount();
        });
    }

    private void ClickerService_ClickBlocked(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            if (_clickerService.IsRunning)
            {
                StatusValueTextBlock.Text = _text.CursorOverApp;
            }
        });
    }

    private void ClickerService_Completed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            ApplyStoppedVisual();
            UpdateClickCount();
            StatusValueTextBlock.Text = _text.Completed;
        });
    }

    private void ClickerService_Failed(object? sender, Exception ex)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            ApplyStoppedVisual();
            StatusValueTextBlock.Text = _text.ErrorStatus(ex.Message);
        });
    }

    private void UpdateClickCount()
    {
        ClickCountValueTextBlock.Text = _clickerService.ClickCount.ToString();
    }

    private static bool CanClick()
    {
        return !NativeWindow.IsCursorOverCurrentProcessWindow();
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        SaveSettings();
        _clickerService.Stop();
        _clickerService.Clicked -= ClickerService_Clicked;
        _clickerService.ClickBlocked -= ClickerService_ClickBlocked;
        _clickerService.Completed -= ClickerService_Completed;
        _clickerService.Failed -= ClickerService_Failed;
        _hotKeyService.Pressed -= HotKeyService_Pressed;
        _hotKeyService.Dispose();

        if (_trayIconService is not null)
        {
            _trayIconService.ShowRequested -= TrayIconService_ShowRequested;
            _trayIconService.StartStopRequested -= TrayIconService_StartStopRequested;
            _trayIconService.ExitRequested -= TrayIconService_ExitRequested;
            _trayIconService.Dispose();
        }

        if (_windowHandle != nint.Zero)
        {
            _ = RemoveWindowSubclass(_windowHandle, _windowSubclassProc, UIntPtr.Zero);
        }
    }

    private nint WindowSubclassProc(nint hWnd, uint uMsg, nuint wParam, nint lParam, UIntPtr uIdSubclass, UIntPtr dwRefData)
    {
        const uint WM_GETMINMAXINFO = 0x0024;

        if (uMsg == WM_GETMINMAXINFO)
        {
            MINMAXINFO minMaxInfo = Marshal.PtrToStructure<MINMAXINFO>(lParam);
            minMaxInfo.ptMinTrackSize.X = MinimumWindowWidth;
            minMaxInfo.ptMinTrackSize.Y = MinimumWindowHeight;
            Marshal.StructureToPtr(minMaxInfo, lParam, true);
            return nint.Zero;
        }

        if (uMsg == TrayIconService.CallbackMessage)
        {
            _trayIconService?.HandleWindowMessage((uint)lParam);
            return nint.Zero;
        }

        return DefSubclassProc(hWnd, uMsg, wParam, lParam);
    }

    private delegate nint SUBCLASSPROC(nint hWnd, uint uMsg, nuint wParam, nint lParam, UIntPtr uIdSubclass, UIntPtr dwRefData);

    [DllImport("comctl32.dll", SetLastError = true)]
    private static extern bool SetWindowSubclass(nint hWnd, SUBCLASSPROC pfnSubclass, UIntPtr uIdSubclass, UIntPtr dwRefData);

    [DllImport("comctl32.dll", SetLastError = true)]
    private static extern bool RemoveWindowSubclass(nint hWnd, SUBCLASSPROC pfnSubclass, UIntPtr uIdSubclass);

    [DllImport("comctl32.dll")]
    private static extern nint DefSubclassProc(nint hWnd, uint uMsg, nuint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MINMAXINFO
    {
        public POINT ptReserved;
        public POINT ptMaxSize;
        public POINT ptMaxPosition;
        public POINT ptMinTrackSize;
        public POINT ptMaxTrackSize;
    }
}
