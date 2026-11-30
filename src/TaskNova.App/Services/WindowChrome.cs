using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using TaskNova.Platform.Windows;

namespace TaskNova.App.Services;

/// <summary>Native title bar in the theme colors (sidebar color of the active theme) and a soft fade-in.</summary>
public static class WindowChrome
{
    private static readonly List<WeakReference<Window>> Windows = [];

    public static void Apply(Window window)
    {
        Windows.Add(new WeakReference<Window>(window));
        window.Closed += (_, _) => Windows.RemoveAll(w => !w.TryGetTarget(out var t) || ReferenceEquals(t, window));
        Backdrop(window);
        Controls.AutoScroll.Attach(window);
        window.Opened += (_, _) =>
        {
            Color(window);
            Backdrop(window);
            Controls.Motion.FadeIn(window.Content as Visual, offsetY: 8, milliseconds: 200);
        };
    }

    /// <summary>After a theme or accent change.</summary>
    public static void RefreshAll()
    {
        Dispatcher.UIThread.Post(() =>
        {
            foreach (var reference in Windows.ToList())
            {
                if (reference.TryGetTarget(out var window))
                {
                    Backdrop(window);
                    if (window.IsVisible)
                    {
                        Color(window);
                    }
                }
            }
        }, DispatcherPriority.Background);
    }

    /// <summary>
    /// Mica themes on Windows 11: Windows draws the Mica material behind the window, the window background stays
    /// transparent. Where Windows refuses Mica (Windows 10, Server, transparency effects off) the theme greys stay.
    /// </summary>
    private static void Backdrop(Window window)
    {
        if (AppearanceService.Instance.MicaActive)
        {
            window.TransparencyLevelHint = [WindowTransparencyLevel.Mica, WindowTransparencyLevel.None];
            if (window.ActualTransparencyLevel == WindowTransparencyLevel.Mica)
            {
                window.Background = Brushes.Transparent;
                return;
            }
        }
        else if (window.TransparencyLevelHint.Count > 0)
        {
            window.TransparencyLevelHint = [];
        }

        if (window.IsSet(TemplatedControl.BackgroundProperty) && ReferenceEquals(window.Background, Brushes.Transparent))
        {
            window.ClearValue(TemplatedControl.BackgroundProperty);
        }
    }

    private static void Color(Window window)
    {
        if (!OperatingSystem.IsWindows() || window.TryGetPlatformHandle()?.Handle is not { } hwnd)
        {
            return;
        }

        var theme = AppearanceService.Instance.Theme;
        DwmTitleBar.Apply(hwnd, theme.BgSidebar, theme.TextPrimary, theme.IsDark,
            systemCaption: AppearanceService.Instance.MicaActive && window.ActualTransparencyLevel == WindowTransparencyLevel.Mica);
    }

    /// <summary>Native handle of a window (owner of Win32 dialogs).</summary>
    public static nint Handle(Window? window) => window?.TryGetPlatformHandle()?.Handle ?? 0;
}
