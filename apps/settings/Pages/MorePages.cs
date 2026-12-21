using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FuraxSettings.Pages;

/// <summary>
/// Les autres catégories de la barre latérale (Bluetooth &amp; devices, Network &amp; Internet,
/// Accounts, Time &amp; language, Gaming, Accessibility, Privacy &amp; security, Windows Update) —
/// même présentation que la page System (titre + lignes de réglage), pour que la fenêtre soit
/// complète comme dans la vidéo. Ce sont des écrans de présentation sans effet système :
/// les vrais réglages réseau/comptes/mises à jour restent dans le panneau Windows (Win+I).
/// </summary>
internal static class MorePages
{
    public static UIElement Build(string key)
    {
        if (key == "update")
        {
            return UpdatePage();
        }

        var (title, rows) = key switch
        {
            "bluetooth" => ("Bluetooth & devices", new (string Icon, string Title, string Sub)[]
            {
                ("E702", "Bluetooth", "Discoverable as \"" + Environment.MachineName + "\""),
                ("E7F8", "Devices", "Mouse, keyboard, pen, audio"),
                ("E749", "Printers & scanners", "Preferences, troubleshoot"),
                ("E962", "Mouse", "Primary button, pointer speed, scroll"),
                ("E765", "Keyboard", "Repeat delay, repeat rate, shortcuts"),
            }),
            "network" => ("Network & Internet", new (string Icon, string Title, string Sub)[]
            {
                ("E701", "Wi-Fi", "Show available networks, manage known networks"),
                ("E839", "Ethernet", "Authentication, IP assignment, DNS"),
                ("E774", "VPN", "Add, connect, manage"),
                ("E774", "Proxy", "Proxy server, setup script"),
            }),
            "accounts" => ("Accounts", new (string Icon, string Title, string Sub)[]
            {
                ("E77B", "Your info", "Profile picture, name, local account"),
                ("E8BD", "Email & accounts", "Accounts used by email, calendar, other apps"),
                ("E72E", "Sign-in options", "Windows Hello, PIN, security key"),
                ("E895", "Windows backup", "Sync settings, preferences, passwords"),
            }),
            "time" => ("Time & language", new (string Icon, string Title, string Sub)[]
            {
                ("E775", "Date & time", "Time zone, automatic clock, sync"),
                ("E774", "Language & region", "Language, region, formatting"),
                ("E8BD", "Speech", "Speech language, microphone, voice"),
            }),
            "gaming" => ("Gaming", new (string Icon, string Title, string Sub)[]
            {
                ("E7FC", "Game bar", "Controller, captures, gaming widget"),
                ("E722", "Captures", "Record what happens on your PC"),
                ("E7E8", "Game Mode", "Prioritize gaming, turn off unnecessary processes"),
            }),
            "accessibility" => ("Accessibility", new (string Icon, string Title, string Sub)[]
            {
                ("E776", "Vision", "Text size, color filters, magnifier, narrator"),
                ("E767", "Hearing", "Mono audio, captions, live captions"),
                ("E8BD", "Speech", "Voice access, speech recognition"),
                ("E765", "Keyboard", "Sticky keys, filter keys, on-screen keyboard"),
            }),
            "privacy" => ("Privacy & security", new (string Icon, string Title, string Sub)[]
            {
                ("EA18", "Windows Security", "Virus & threat protection, firewall, network"),
                ("E81D", "Find my device", "Track your device, lock it remotely"),
                ("E72E", "Device encryption", "Encrypt your device, BitLocker"),
                ("E722", "Camera", "Control camera access"),
                ("E720", "Microphone", "Control microphone access"),
            }),
            _ => ("System", new (string Icon, string Title, string Sub)[]
            {
                ("E7F4", "Display", "Monitors, brightness, night light"),
            }),
        };

        var stack = new StackPanel { MaxWidth = 780 };
        stack.Children.Add(Chrome.PageTitle(title));
        foreach (var (icon, rowTitle, sub) in rows)
        {
            stack.Children.Add(Chrome.Row(icon, rowTitle, sub));
        }
        return stack;
    }

    private static UIElement UpdatePage()
    {
        var stack = new StackPanel { MaxWidth = 780 };
        stack.Children.Add(Chrome.PageTitle("Windows Update"));

        var card = Chrome.Card(padding: 22, marginBottom: 14);
        var col = new StackPanel();
        col.Children.Add(new TextBlock { Text = "You're up to date", FontSize = 18, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
        col.Children.Add(new TextBlock { Text = "Last checked: today, 12:00", FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 4, 0, 14) });

        var button = new Border
        {
            CornerRadius = new CornerRadius(999),
            Background = Theme.TabGradient(),
            Padding = new Thickness(20, 9, 20, 9),
            HorizontalAlignment = HorizontalAlignment.Left,
            Cursor = Cursors.Hand,
            Child = new TextBlock { Text = "Check for updates", FontSize = 13, Foreground = Brushes.White, FontWeight = FontWeights.SemiBold },
        };
        button.MouseLeftButtonUp += (_, _) =>
        {
            // écran de présentation : seul le vrai Windows Update fait foi (Win+I)
            button.Opacity = 0.6;
        };
        col.Children.Add(button);
        card.Child = col;
        stack.Children.Add(card);

        stack.Children.Add(Chrome.Row("E777", "Pause updates", "Pause for 1 week"));
        stack.Children.Add(Chrome.Row("E895", "Update history", "Installed updates, failed updates"));
        stack.Children.Add(Chrome.Row("E945", "Advanced options", "Delivery optimization, optional updates"));
        return stack;
    }
}
