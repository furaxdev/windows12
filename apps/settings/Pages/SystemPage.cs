using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FuraxSettings.Pages;

/// <summary>
/// Page « System » — calquée sur la frame 444 s de la vidéo : titre "System", bloc appareil
/// (crop exact de la vidéo : miniature, nom du PC, CPU, RAM, Microsoft 365, OneDrive,
/// Automatic Updates) posé à (293,158) taille 860×235, puis les lignes 824×88 à y 401/497/593/689
/// avec les icônes filaires croppées de la vidéo (Display, Sound, Notifications, Focus assist).
/// </summary>
internal static class SystemPage
{
    public static void Build(Canvas c)
    {
        Chrome.Title(c, "System");

        var hero = Assets.Img("hero_system_dark.png", 333, 170);
        c.Children.Add(hero);

        Chrome.Row(c, 308, "srow_1.png", "Display", "Monitors, brightness, night light, display profile");
        Chrome.Row(c, 402, "srow_2.png", "Sound", "Volume levels, output, input, sound devices");
        Chrome.Row(c, 496, "srow_3.png", "Notifications", "Alerts from apps and system");
        Chrome.Row(c, 590, "srow_4.png", "Focus assist", "Notifications, automatic rules");
        Chrome.Row(c, 684, "srow_5.png", "Power & battery", "Sleep, battery usage, battery saver");
    }
}
