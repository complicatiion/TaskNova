using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace TaskNova.App.Controls;

/// <summary>
/// Browser-like auto scroll: press the mouse wheel, move up/down to scroll the list or page under the pointer.
/// Hold + move: ends on release. Short click: stays on until the next click, Esc or switching to another window.
/// </summary>
public sealed class AutoScroll
{
    private const double DeadZone = 10;
    private readonly Window _window;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private ScrollViewer? _target;
    private IPointer? _pointer;
    private Cursor? _previousCursor;
    private Point _origin;
    private Point _position;
    private DateTime _started;
    private bool _moved;

    private AutoScroll(Window window)
    {
        _window = window;
        _timer.Tick += (_, _) => Step();
        window.AddHandler(InputElement.PointerPressedEvent, OnPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        window.AddHandler(InputElement.PointerMovedEvent, OnMoved, RoutingStrategies.Tunnel, handledEventsToo: true);
        window.AddHandler(InputElement.PointerReleasedEvent, OnReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
        window.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
        window.Deactivated += (_, _) => Stop();
        window.Closed += (_, _) => Stop();
    }

    public static void Attach(Window window) => _ = new AutoScroll(window);

    private bool Active => _target is not null;

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Active)
        {
            // Any click ends auto scroll and is swallowed.
            Stop();
            e.Handled = true;
            return;
        }

        var point = e.GetCurrentPoint(_window);
        if (point.Properties.PointerUpdateKind != PointerUpdateKind.MiddleButtonPressed ||
            FindScrollable(e.Source as Visual) is not { } target)
        {
            return;
        }

        _target = target;
        _origin = _position = point.Position;
        _started = DateTime.UtcNow;
        _moved = false;
        _pointer = e.Pointer;
        _pointer.Capture(_window);
        _previousCursor = _window.Cursor;
        _window.Cursor = new Cursor(StandardCursorType.SizeNorthSouth);
        _timer.Start();
        e.Handled = true;
    }

    private void OnMoved(object? sender, PointerEventArgs e)
    {
        if (!Active)
        {
            return;
        }

        _position = e.GetPosition(_window);
        if (Math.Abs(_position.Y - _origin.Y) > DeadZone)
        {
            _moved = true;
        }
    }

    private void OnReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (Active && e.InitialPressMouseButton == MouseButton.Middle &&
            (_moved || DateTime.UtcNow - _started > TimeSpan.FromMilliseconds(400)))
        {
            Stop();
            e.Handled = true;
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (Active && e.Key == Key.Escape)
        {
            Stop();
            e.Handled = true;
        }
    }

    private void Step()
    {
        if (_target is not { } target || !target.IsEffectivelyVisible || target.GetVisualRoot() is null)
        {
            Stop();
            return;
        }

        var distance = _position.Y - _origin.Y;
        if (Math.Abs(distance) <= DeadZone)
        {
            return;
        }

        // Faster the further the pointer is from the start point (about 20 … 2000 px/s).
        var speed = Math.Pow(Math.Abs(distance) - DeadZone, 1.25) * 0.12;
        var max = Math.Max(0, target.Extent.Height - target.Viewport.Height);
        var y = Math.Clamp(target.Offset.Y + Math.Sign(distance) * Math.Min(speed, 40), 0, max);
        target.Offset = target.Offset.WithY(y);
    }

    private void Stop()
    {
        if (!Active)
        {
            return;
        }

        _timer.Stop();
        _target = null;
        _pointer?.Capture(null);
        _pointer = null;
        _window.Cursor = _previousCursor;
    }

    /// <summary>Innermost scroll viewer under the pointer that can scroll vertically.</summary>
    private static ScrollViewer? FindScrollable(Visual? source)
    {
        for (var visual = source; visual is not null; visual = visual.GetVisualParent())
        {
            if (visual is ScrollViewer viewer && viewer.Extent.Height > viewer.Viewport.Height + 1)
            {
                return viewer;
            }
        }

        return null;
    }
}
