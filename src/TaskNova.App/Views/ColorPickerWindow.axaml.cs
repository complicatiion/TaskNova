using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using TaskNova.Core.Appearance;

namespace TaskNova.App.Views;

/// <summary>Custom accent color: Avalonia color picker in the app theme (replaces the Windows color dialog).</summary>
public partial class ColorPickerWindow : Window
{
    public ColorPickerWindow()
    {
        InitializeComponent();
        Services.WindowChrome.Apply(this);
    }

    /// <param name="initial">Current custom color.</param>
    /// <param name="palette">Accent presets and recently chosen colors (palette tab).</param>
    public ColorPickerWindow(Rgb initial, IEnumerable<Rgb> palette) : this()
    {
        Picker.Color = Color.FromRgb(initial.R, initial.G, initial.B);
        Picker.PaletteColors = palette.Select(c => Color.FromRgb(c.R, c.G, c.B)).ToList();
    }

    public Rgb Picked => new(Picker.Color.R, Picker.Color.G, Picker.Color.B);

    private void OnConfirm(object? sender, RoutedEventArgs e) => Close(true);

    private void OnCancel(object? sender, RoutedEventArgs e) => Close(false);
}
