using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace TaskNova.Platform.Windows;

/// <summary>
/// Light or dark for the menus Windows draws itself (the tray icon menu): uxtheme's preferred app mode
/// (SetPreferredAppMode, ordinal 135, Windows 10 1903+). Everything else is drawn by Avalonia.
/// </summary>
public static partial class NativeMenuTheme
{
    private enum PreferredAppMode
    {
        Default = 0,
        AllowDark = 1,
        ForceDark = 2,
        ForceLight = 3
    }

    [LibraryImport("uxtheme.dll", EntryPoint = "#135")]
    private static partial int SetPreferredAppMode(int mode);

    [LibraryImport("uxtheme.dll", EntryPoint = "#136")]
    private static partial void FlushMenuThemes();

    public static void Apply(bool dark)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 18362))
        {
            return;
        }

        try
        {
            SetPreferredAppMode((int)(dark ? PreferredAppMode.ForceDark : PreferredAppMode.ForceLight));
            FlushMenuThemes();
        }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException)
        {
            // Older or stripped-down Windows (Server Core): menus keep the system look.
        }
    }
}

/// <summary>
/// Start values chosen in the setup (SOFTWARE\sksdesign\TaskNova\Defaults in HKCU or HKLM). They are applied once, on the first start
/// of a user without settings – afterwards only the settings count.
/// </summary>
public static class InstallDefaults
{
    private const string Key = @"SOFTWARE\sksdesign\TaskNova\Defaults";

    /// <summary>Null when the setup did not set the value (portable version, older setup).</summary>
    public static bool? ShowHints() => ReadBool("ShowHints");

    /// <summary>Use the Windows accent color (setup checkbox); null = not set.</summary>
    public static bool? WindowsAccent() => ReadBool("WindowsAccent");

    private static bool? ReadBool(string name)
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        try
        {
            // "Only for me" installs write to HKCU, installs for all users to HKLM.
            foreach (var root in new[] { Registry.CurrentUser, Registry.LocalMachine })
            {
                using var key = root.OpenSubKey(Key);
                if (key?.GetValue(name) is int value)
                {
                    return value != 0;
                }
            }

            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }
}

/// <summary>Whether the Windows 11 Mica backdrop can be used (Windows 11 22000+ with transparency effects on).</summary>
public static class Backdrop
{
    public static bool MicaSupported()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            return false;
        }

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("EnableTransparency") is not int enabled || enabled != 0;
        }
        catch (Exception)
        {
            return true;
        }
    }
}
