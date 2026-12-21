using System.Windows.Controls;

namespace FuraxSettings.Pages;

/// <summary>
/// Les autres catégories de la barre latérale — même grille que la vidéo (titre + 4 lignes
/// 824×88 à y 401/497/593/689) avec les crops d'icônes de la vidéo. Écrans de présentation :
/// les vrais réglages réseau/comptes/mises à jour restent dans le panneau Windows (Win+I).
/// </summary>
internal static class MorePages
{
    public static void Build(Canvas c, string key)
    {
        var (title, rows) = key switch
        {
            "bluetooth" => ("Bluetooth & devices", new (string Icon, string Title, string Sub)[]
            {
                ("row_colors.png", "Bluetooth", "Pair, connect, manage devices"),
                ("row_background.png", "Devices", "Mouse, keyboard, pen, audio"),
                ("row_themes.png", "Printers & scanners", "Preferences, troubleshoot"),
                ("row_lockscreen.png", "Mouse", "Primary button, pointer speed, scroll"),
            }),
            "network" => ("Network & Internet", new (string Icon, string Title, string Sub)[]
            {
                ("row_background.png", "Wi-Fi", "Show available networks, manage known networks"),
                ("row_colors.png", "Ethernet", "Authentication, DNS, IP assignment"),
                ("row_themes.png", "VPN", "Add, connect, manage"),
                ("row_lockscreen.png", "Proxy", "Proxy server, setup script"),
            }),
            "accounts" => ("Accounts", new (string Icon, string Title, string Sub)[]
            {
                ("row_lockscreen.png", "Your info", "Profile picture, name, local account"),
                ("row_background.png", "Email & accounts", "Accounts used by email, calendar, other apps"),
                ("row_colors.png", "Sign-in options", "Windows Hello, PIN, security key"),
                ("row_themes.png", "Windows backup", "Sync settings, preferences, passwords"),
            }),
            "time" => ("Time & language", new (string Icon, string Title, string Sub)[]
            {
                ("row_themes.png", "Date & time", "Time zone, automatic clock, sync"),
                ("row_colors.png", "Language & region", "Preferred languages, country or region"),
                ("row_background.png", "Speech", "Speech language, microphone, voice"),
                ("row_lockscreen.png", "Typing", "Touch keyboard, suggestion settings"),
            }),
            "gaming" => ("Gaming", new (string Icon, string Title, string Sub)[]
            {
                ("row_colors.png", "Game bar", "Controller, captures, gaming widget"),
                ("row_background.png", "Captures", "Record what happens on your PC"),
                ("row_themes.png", "Game Mode", "Prioritize gaming, turn off background activity"),
                ("row_lockscreen.png", "Graphics", "Default graphics settings"),
            }),
            "accessibility" => ("Accessibility", new (string Icon, string Title, string Sub)[]
            {
                ("row_colors.png", "Vision", "Text size, color filters, magnifier, narrator"),
                ("row_themes.png", "Hearing", "Mono audio, captions, live captions"),
                ("row_background.png", "Speech", "Voice access, speech recognition"),
                ("row_lockscreen.png", "Keyboard", "Sticky keys, filter keys, on-screen keyboard"),
            }),
            "privacy" => ("Privacy & security", new (string Icon, string Title, string Sub)[]
            {
                ("row_lockscreen.png", "Windows Security", "Virus & threat protection, firewall, network"),
                ("row_background.png", "Find my device", "Track your device, lock it remotely"),
                ("row_colors.png", "Device encryption", "Encrypt your device, BitLocker"),
                ("row_themes.png", "Camera & microphone", "Control access to camera and microphone"),
            }),
            "update" => ("Windows Update", new (string Icon, string Title, string Sub)[]
            {
                ("row_colors.png", "You're up to date", "Last checked: 12 hours ago"),
                ("row_background.png", "Pause updates", "Pause for 1 week"),
                ("row_themes.png", "Update history", "Installed updates, failed updates"),
                ("row_lockscreen.png", "Advanced options", "Delivery optimization, optional updates"),
            }),
            _ => ("System", new (string Icon, string Title, string Sub)[]
            {
                ("row_background.png", "Display", "Monitors, brightness, night light, display profile"),
            }),
        };

        Chrome.Title(c, title);
        double y = 401;
        foreach (var (icon, rowTitle, sub) in rows)
        {
            Chrome.Row(c, y, icon, rowTitle, sub);
            y += 96;
        }
    }
}
