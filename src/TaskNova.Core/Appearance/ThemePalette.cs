namespace TaskNova.Core.Appearance;

/// <summary>Effective theme after resolving "system".</summary>
public enum ThemeKind
{
    Dark,
    Shadow,
    Light,

    /// <summary>Windows 11 Mica, dark (neutral greys, translucent window backdrop on Windows 11).</summary>
    MicaDark,

    /// <summary>Windows 11 Mica, light.</summary>
    MicaLight
}

/// <summary>
/// Neutral colors of one theme. Built from the TaskNova palette #0B1026 · #2B2D42 · #EF476F · #FFD6E0 · #F8F9FF.
/// Text tokens reach at least 4.5:1 against card and raised surfaces (checked by unit tests).
/// </summary>
public sealed record ThemePalette(
    ThemeKind Kind,
    Rgb BgApp,
    Rgb BgSidebar,
    Rgb SurfaceCard,
    Rgb SurfaceRaised,
    Rgb SurfaceHover,
    Rgb Border,
    Rgb TextPrimary,
    Rgb TextSecondary,
    Rgb TextDisabled,
    Rgb Safe,
    Rgb Moderate,
    Rgb Deep,
    Rgb Info,
    Rgb Danger)
{
    public bool IsDark => Kind is not (ThemeKind.Light or ThemeKind.MicaLight);

    /// <summary>Mica themes: the window backdrop is the Windows 11 Mica material where available.</summary>
    public bool IsMica => Kind is ThemeKind.MicaDark or ThemeKind.MicaLight;

    /// <summary>Windows 11 dark: the colors of the Windows 11 dark mode (Settings app, Explorer).</summary>
    public static ThemePalette MicaDark { get; } = new(
        ThemeKind.MicaDark,
        BgApp: Rgb.FromHex("#202020"),
        BgSidebar: Rgb.FromHex("#202020"),
        SurfaceCard: Rgb.FromHex("#2B2B2B"),
        SurfaceRaised: Rgb.FromHex("#323232"),
        SurfaceHover: Rgb.FromHex("#3B3B3B"),
        Border: Rgb.FromHex("#3F3F3F"),
        TextPrimary: Rgb.FromHex("#FFFFFF"),
        TextSecondary: Rgb.FromHex("#C8C8C8"),
        TextDisabled: Rgb.FromHex("#787878"),
        Safe: Rgb.FromHex("#6CCB5F"),
        Moderate: Rgb.FromHex("#FCE100"),
        Deep: Rgb.FromHex("#FF9A6B"),
        Info: Rgb.FromHex("#60CDFF"),
        Danger: Rgb.FromHex("#C42B1C"));

    /// <summary>Windows 11 light: the colors of the Windows 11 light mode.</summary>
    public static ThemePalette MicaLight { get; } = new(
        ThemeKind.MicaLight,
        BgApp: Rgb.FromHex("#F3F3F3"),
        BgSidebar: Rgb.FromHex("#EEEEEE"),
        SurfaceCard: Rgb.FromHex("#FBFBFB"),
        SurfaceRaised: Rgb.FromHex("#F5F5F5"),
        SurfaceHover: Rgb.FromHex("#EAEAEA"),
        Border: Rgb.FromHex("#E0E0E0"),
        TextPrimary: Rgb.FromHex("#1B1B1B"),
        TextSecondary: Rgb.FromHex("#5D5D5D"),
        TextDisabled: Rgb.FromHex("#A0A0A0"),
        Safe: Rgb.FromHex("#0F7B0F"),
        Moderate: Rgb.FromHex("#8A5300"),
        Deep: Rgb.FromHex("#A3400B"),
        Info: Rgb.FromHex("#005FB8"),
        Danger: Rgb.FromHex("#C42B1C"));

    /// <summary>Navy: Fluent dark templates, palette #0B1026 / #2B2D42.</summary>
    public static ThemePalette Dark { get; } = new(
        ThemeKind.Dark,
        BgApp: Rgb.FromHex("#0B1026"),
        BgSidebar: Rgb.FromHex("#0F1530"),
        SurfaceCard: Rgb.FromHex("#141A36"),
        SurfaceRaised: Rgb.FromHex("#1C2242"),
        SurfaceHover: Rgb.FromHex("#252B4A"),
        Border: Rgb.FromHex("#2B2D42"),
        TextPrimary: Rgb.FromHex("#F8F9FF"),
        TextSecondary: Rgb.FromHex("#A9AEC8"),
        TextDisabled: Rgb.FromHex("#6E7391"),
        Safe: Rgb.FromHex("#5BD69A"),
        Moderate: Rgb.FromHex("#F5B740"),
        Deep: Rgb.FromHex("#FF8A5B"),
        Info: Rgb.FromHex("#6AB4F5"),
        Danger: Rgb.FromHex("#C62828"));

    /// <summary>"Shadow": neutral dark greys without any blue tint (background #202020). Runs on the Fluent dark templates.</summary>
    public static ThemePalette Shadow { get; } = new(
        ThemeKind.Shadow,
        BgApp: Rgb.FromHex("#2A2A2A"),
        BgSidebar: Rgb.FromHex("#252525"),
        SurfaceCard: Rgb.FromHex("#333333"),
        SurfaceRaised: Rgb.FromHex("#3B3B3B"),
        SurfaceHover: Rgb.FromHex("#444444"),
        Border: Rgb.FromHex("#4A4A4A"),
        TextPrimary: Rgb.FromHex("#F5F5F5"),
        TextSecondary: Rgb.FromHex("#BEBEBE"),
        TextDisabled: Rgb.FromHex("#8A8A8A"),
        Safe: Rgb.FromHex("#5BD69A"),
        Moderate: Rgb.FromHex("#F5B740"),
        Deep: Rgb.FromHex("#FF8A5B"),
        Info: Rgb.FromHex("#6AB4F5"),
        Danger: Rgb.FromHex("#C62828"));

    /// <summary>Soft light: muted greys instead of pure white (less glare), dark navy text.</summary>
    public static ThemePalette Light { get; } = new(
        ThemeKind.Light,
        BgApp: Rgb.FromHex("#E8EAEF"),
        BgSidebar: Rgb.FromHex("#E1E4EA"),
        SurfaceCard: Rgb.FromHex("#F2F3F6"),
        SurfaceRaised: Rgb.FromHex("#E6E8EE"),
        SurfaceHover: Rgb.FromHex("#DCDFE7"),
        Border: Rgb.FromHex("#CDD1DA"),
        TextPrimary: Rgb.FromHex("#0B1026"),
        TextSecondary: Rgb.FromHex("#454B66"),
        TextDisabled: Rgb.FromHex("#868BA3"),
        Safe: Rgb.FromHex("#1A6E44"),
        Moderate: Rgb.FromHex("#8F5206"),
        Deep: Rgb.FromHex("#A63A0B"),
        Info: Rgb.FromHex("#1B528A"),
        Danger: Rgb.FromHex("#B91C1C"));

    public static ThemePalette For(ThemeKind kind) => kind switch
    {
        ThemeKind.Light => Light,
        ThemeKind.Shadow => Shadow,
        ThemeKind.MicaDark => MicaDark,
        ThemeKind.MicaLight => MicaLight,
        _ => Dark
    };

    /// <summary>Soft background of a status color (badges, notices).</summary>
    public Rgb Soft(Rgb color) => ColorMath.Mix(SurfaceCard, color, IsDark ? 0.18 : 0.12);

    /// <summary>Grid lines in the charts.</summary>
    public Rgb ChartGrid => ColorMath.Mix(SurfaceCard, TextPrimary, IsDark ? 0.08 : 0.07);
}
