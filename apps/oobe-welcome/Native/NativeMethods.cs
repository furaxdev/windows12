using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace OobeWelcome.Native;

/// <summary>
/// Wrappers Win32/registre RÉELS (pas de simulation) pour appliquer thème/accent/fond
/// d'écran depuis notre propre écran "Personnaliser" (apps/oobe-welcome). Mêmes clés que
/// builder/modules/46-theme.sh (déjà vérifiées par hivexget sur une vraie ISO générée) —
/// ici on les écrit en LIVE via les API/cmdlets .NET standard pendant que l'utilisateur est
/// connecté, pas offline sur une ruche démontée. L'application réelle au clic reste
/// UNCONFIRMED (pas de boot Windows possible dans cet environnement), mais la logique
/// d'écriture elle-même est la même que celle déjà validée pour le build offline.
/// </summary>
public static class NativeMethods
{
    private const int SPI_SETDESKWALLPAPER = 0x0014;
    private const int SPIF_UPDATEINIFILE = 0x01;
    private const int SPIF_SENDCHANGE = 0x02;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, int uiParam, string pvParam, int fWinIni);

    /// <summary>
    /// Extrait une image embarquée (voir OobeWelcome.csproj) vers un fichier réel sur disque
    /// — SystemParametersInfo exige un chemin de fichier, pas un flux en mémoire.
    /// </summary>
    public static string? ExtractEmbeddedImage(string logicalName)
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream? stream = assembly.GetManifestResourceStream(logicalName);
            if (stream is null) return null;

            var dir = Path.Combine(Path.GetTempPath(), "Windows12OobeWallpapers");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, logicalName);
            using (var file = File.Create(path))
            {
                stream.CopyTo(file);
            }
            return path;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Applique un fond d'écran réel (fichier sur disque) via l'API Win32 publique.</summary>
    public static bool SetWallpaper(string filePath)
    {
        try
        {
            return SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, filePath, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Thème clair/sombre — mêmes clés que builder/modules/46-theme.sh
    /// (HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize).
    /// </summary>
    public static void SetDarkMode(bool dark)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            key.SetValue("AppsUseLightTheme", dark ? 0 : 1, RegistryValueKind.DWord);
            key.SetValue("SystemUsesLightTheme", dark ? 0 : 1, RegistryValueKind.DWord);
        }
        catch
        {
            /* non-fatal : un échec d'écriture registre ne doit jamais bloquer l'OOBE */
        }
    }

    /// <summary>
    /// Substitution de police système (clé HKCU, prioritaire sur HKLM — n'affecte que
    /// l'utilisateur courant, pas besoin de droits admin). "Segoe UI (par défaut)" =
    /// fontName null/vide => supprime la valeur (retour au stock) ; sinon la définit.
    /// Les fichiers Inter.ttf/Manrope.ttf sont déposés + enregistrés par
    /// builder/modules/48h-font-family-experimental.sh, indépendamment de ce choix —
    /// cette méthode ne fait QUE la substitution, jamais le dépôt/enregistrement lui-même.
    /// </summary>
    public static void SetSystemFontSubstitute(string? fontName)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Windows NT\CurrentVersion\FontSubstitutes");
            if (string.IsNullOrEmpty(fontName))
            {
                key.DeleteValue("Segoe UI", throwOnMissingValue: false);
            }
            else
            {
                key.SetValue("Segoe UI", fontName, RegistryValueKind.String);
            }
        }
        catch
        {
            /* non-fatal */
        }
    }

    /// <summary>
    /// Couleur d'accent manuelle. Clé communautairement documentée (utilisée par plusieurs
    /// outils de theming Windows connus), PAS une ADMX officielle — contrairement à
    /// AppsUseLightTheme/ColorPrevalence qui sont, elles, déjà confirmées par hivexget dans
    /// ce projet. Format DWORD 0xAABBGGRR (alpha + BGR, PAS RGB).
    /// </summary>
    public static void SetAccentColor(byte r, byte g, byte b)
    {
        try
        {
            uint abgr = 0xFF000000u | ((uint)b << 16) | ((uint)g << 8) | r;
            using var dwm = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\DWM");
            dwm.SetValue("AccentColor", unchecked((int)abgr), RegistryValueKind.DWord);
            dwm.SetValue("ColorizationColor", unchecked((int)abgr), RegistryValueKind.DWord);

            using var personalize = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            personalize.SetValue("ColorPrevalence", 1, RegistryValueKind.DWord);
        }
        catch
        {
            /* non-fatal */
        }
    }
}
