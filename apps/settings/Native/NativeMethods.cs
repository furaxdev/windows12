using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace FuraxSettings.Native;

/// <summary>
/// Wrappers Win32/registre RÉELS (pas de simulation), mêmes mécanismes que
/// apps/oobe-welcome/Native/NativeMethods.cs (dupliqué ici volontairement : ce projet n'a
/// pas de bibliothèque partagée entre apps, chacune reste autonome/self-contained, même
/// convention que le reste du dépôt).
/// </summary>
public static class NativeMethods
{
    private const int SPI_SETDESKWALLPAPER = 0x0014;
    private const int SPIF_UPDATEINIFILE = 0x01;
    private const int SPIF_SENDCHANGE = 0x02;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, int uiParam, string pvParam, int fWinIni);

    public static string? ExtractEmbeddedImage(string logicalName)
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream? stream = assembly.GetManifestResourceStream(logicalName);
            if (stream is null) return null;
            var dir = Path.Combine(Path.GetTempPath(), "Windows12SettingsWallpapers");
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
            /* non-fatal */
        }
    }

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

    public static void SetSystemFontSubstitute(string? fontName)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Windows NT\CurrentVersion\FontSubstitutes");
            if (string.IsNullOrEmpty(fontName))
                key.DeleteValue("Segoe UI", throwOnMissingValue: false);
            else
                key.SetValue("Segoe UI", fontName, RegistryValueKind.String);
        }
        catch
        {
            /* non-fatal */
        }
    }

    /// <summary>
    /// Active/désactive le démarrage automatique d'une des apps Furax déjà déposées par le
    /// builder (Cortana/Taskbar), en ajoutant/retirant leur clé Run — ne lance/arrête RIEN
    /// tout de suite, juste le comportement au PROCHAIN login (cohérent avec le fait que ces
    /// apps gèrent déjà elles-mêmes leur propre cycle de vie une fois lancées).
    /// </summary>
    public static void SetAppAutostart(string valueName, string exePath, bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run");
            if (enabled)
                key.SetValue(valueName, exePath, RegistryValueKind.String);
            else
                key.DeleteValue(valueName, throwOnMissingValue: false);
        }
        catch
        {
            /* non-fatal */
        }
    }

    public static bool IsAppAutostartEnabled(string valueName)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run");
            return key?.GetValue(valueName) is not null;
        }
        catch
        {
            return false;
        }
    }
}
