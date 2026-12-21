using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FuraxSettings.Native;

namespace FuraxSettings.Pages;

/// <summary>
/// Page « Apps » — même grille que la vidéo (titre + lignes 824×88 à y 401/497/593/689) :
/// active/désactive le démarrage automatique des apps Furax (clé Run, vrai appel registre)
/// et donne accès à la page About Furax.
/// </summary>
internal static class AppsPage
{
    public static void Build(Canvas c)
    {
        Chrome.Title(c, "Apps");

        Chrome.Row(c, 401, "row_themes.png", "Furax Cortana",
            "Assistant local (100% offline), actions soumises à confirmation",
            right: Toggle("Windows12Cortana", @"C:\Windows12\cortana\Cortana.exe"));

        Chrome.Row(c, 497, "row_background.png", "Barre des tâches flottante",
            "Remplace visuellement la barre des tâches par 3 pilules flottantes",
            right: Toggle("Windows12Taskbar", @"C:\Windows12\taskbar\Taskbar.exe"));

        Chrome.Row(c, 593, "row_colors.png", "Installed apps", "Uninstall, defaults, optional features");
        Chrome.Row(c, 689, "row_lockscreen.png", "About Furax", "Ce panneau n'est pas le vrai Windows Settings",
            () => Program.Navigate("about"));
    }

    private static CheckBox Toggle(string runValueName, string exePath)
    {
        var toggle = new CheckBox { VerticalAlignment = VerticalAlignment.Center, IsChecked = SafeIsEnabled(runValueName) };
        toggle.Checked += (_, _) => SafeSet(runValueName, exePath, true);
        toggle.Unchecked += (_, _) => SafeSet(runValueName, exePath, false);
        return toggle;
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
