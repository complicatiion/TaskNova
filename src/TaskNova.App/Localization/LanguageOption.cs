using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace TaskNova.App.Localization;

/// <summary>Language with flat flag icon.</summary>
public sealed record LanguageOption(string Code, string Name, Bitmap? Flag)
{
    private static readonly Lazy<IReadOnlyList<LanguageOption>> Catalog = new(() =>
        Loc.Languages.Select(l => new LanguageOption(l.Code, l.Name, LoadFlag(l.Code))).ToList());

    public static IReadOnlyList<LanguageOption> All => Catalog.Value;

    public static LanguageOption Current => All.FirstOrDefault(l => l.Code == Loc.Language) ?? All[0];

    /// <summary>Code of the "automatic" entry (no language saved: follows Windows).</summary>
    public const string AutoCode = "auto";

    /// <summary>Language Windows uses (display language, region or keyboard); English when not German.</summary>
    public static string DetectedCode => OperatingSystem.IsWindows() ? global::TaskNova.Platform.Windows.SystemLanguage.Detect() : Loc.DefaultLanguage;

    /// <summary>"Automatic (Deutsch)" with the flag of the detected language.</summary>
    public static LanguageOption Auto
    {
        get
        {
            var detected = All.FirstOrDefault(l => l.Code == DetectedCode) ?? All[0];
            return new LanguageOption(AutoCode, $"{Loc.T("LangAuto")} ({detected.Name})", detected.Flag);
        }
    }

    /// <summary>Settings list: automatic first, then the languages.</summary>
    public static IReadOnlyList<LanguageOption> WithAuto() => [Auto, .. All];

    private static Bitmap? LoadFlag(string code)
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri($"avares://tasknova/Assets/flag-{code}.png"));
            return new Bitmap(stream);
        }
        catch
        {
            return null;
        }
    }

    public override string ToString() => Name;
}
