using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FuraxSettings.Native;

namespace FuraxSettings.Pages;

/// <summary>
/// Page « Apps » — active/désactive le démarrage automatique des apps déjà déposées par le
/// builder (Cortana, Taskbar), si leurs modules expérimentaux étaient activés au build.
/// Ne dépose ni ne compile rien elle-même : juste la clé Run. Les 2 lignes « Installed apps »
/// et « Advanced app settings » sont là pour la ressemblance avec la vidéo (sans effet).
/// </summary>
internal static class AppsPage
{
    public static UIElement Build()
    {
        var stack = new StackPanel { MaxWidth = 780 };
        stack.Children.Add(Chrome.PageTitle("Apps"));

        stack.Children.Add(ToggleRow(
            "E8BD",
            "Furax Cortana",
            "Assistant local (100% offline), actions soumises à confirmation.",
            "Windows12Cortana",
            @"C:\Windows12\cortana\Cortana.exe"));

        stack.Children.Add(ToggleRow(
            "E71D",
            "Barre des tâches flottante",
            "Remplace visuellement la barre des tâches par 3 pilules flottantes.",
            "Windows12Taskbar",
            @"C:\Windows12\taskbar\Taskbar.exe"));

        stack.Children.Add(Chrome.Row("E71D", "Installed apps", "Uninstall, defaults, optional features"));
        stack.Children.Add(Chrome.Row("E713", "Advanced app settings", "Archive apps, app permissions, aliases"));

        return stack;
    }

    private static FrameworkElement ToggleRow(string icon, string title, string subtitle, string runValueName, string exePath)
    {
        var toggle = new CheckBox
        {
            VerticalAlignment = VerticalAlignment.Center,
            IsChecked = SafeIsEnabled(runValueName),
        };
        toggle.Checked += (_, _) => SafeSet(runValueName, exePath, true);
        toggle.Unchecked += (_, _) => SafeSet(runValueName, exePath, false);
        return Chrome.Row(icon, title, subtitle, null, false, toggle);
    }

    private static bool SafeIsEnabled(string runValueName)
    {
        try { return NativeMethods.IsAppAutostartEnabled(runValueName); }
        catch { return false; }
    }

    private static void SafeSet(string runValueName, string exePath, bool enabled)
    {
        try { NativeMethods.SetAppAutostart(runValueName, exePath, enabled); }
        catch { /* pas bloquant */ }
    }
}
