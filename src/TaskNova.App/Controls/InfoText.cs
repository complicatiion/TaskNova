using Avalonia;
using Avalonia.Controls.Primitives;

namespace TaskNova.App.Controls;

/// <summary>Introduction / hint text of a card: small round info symbol in the accent color left of a muted, wrapping text.</summary>
/// <remarks>All hint texts follow the "Show hint texts" setting (<see cref="Hints"/>).</remarks>
public class InfoText : TemplatedControl
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<InfoText, string?>(nameof(Text));

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Hints.Changed += Update;
        Update();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Hints.Changed -= Update;
        base.OnDetachedFromVisualTree(e);
    }

    private void Update() => IsVisible = Hints.Show;
}

/// <summary>Global switch for the hint texts (Settings → Quick settings → Show hint texts).</summary>
public static class Hints
{
    private static bool _show = true;

    public static event Action? Changed;

    public static bool Show
    {
        get => _show;
        set
        {
            if (_show == value)
            {
                return;
            }

            _show = value;
            Changed?.Invoke();
        }
    }
}
