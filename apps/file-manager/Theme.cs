using System.Windows;
using System.Windows.Media;

namespace Windows12Files;

/// <summary>
/// Palette "File explorer Windows 12" — échantillonnée directement sur la vidéo concept
/// (frame à 06:44, Windows_12.1.mp4). La fenêtre réelle est en acrylic translucide (le
/// wallpaper transparaît), donc les fonds sont approximés par un dégradé sombre violet/nuit.
/// </summary>
internal static class Theme
{
    public static Color Hex(string hex) => (Color)ColorConverter.ConvertFromString(hex);
    public static SolidColorBrush Solid(string hex) => new SolidColorBrush(Hex(hex));

    // Textes
    public static readonly Brush Text = Solid("#FBF4FF");
    public static readonly Brush TextMuted = Solid("#B9AECF");
    public static readonly Brush TextDim = Solid("#8A7FA6");

    // Surfaces (translucides blanc par-dessus le dégradé)
    public static readonly Brush Card = Solid("#14FFFFFF");
    public static readonly Brush CardBorder = Solid("#1EFFFFFF");
    public static readonly Brush Tile = Solid("#17FFFFFF");
    public static readonly Brush TileHover = Solid("#2BFFFFFF");
    public static readonly Brush NavSel = Solid("#22FFFFFF");
    public static readonly Brush SearchPill = Solid("#33100A1E");

    // Accents (palette projet)
    public static readonly Brush Violet = Solid("#A78BFA");
    public static readonly Brush Magenta = Solid("#F472B6");
    public static readonly Brush Bleu = Solid("#5B6CF0");
    public static readonly Brush Turq = Solid("#2DD4BF");
    public static readonly Brush Amber = Solid("#FFD45B");
    public static readonly Brush Green = Solid("#34D399");
    public static readonly Brush Red = Solid("#F87171");
    public static readonly Brush Pink = Solid("#F9A8D4");

    /// <summary>Fond de fenêtre acrylic approximé (dégradé nuit violet, bleed rosé en bas-gauche).</summary>
    public static Brush WindowBackground()
    {
        var g = new RadialGradientBrush
        {
            GradientOrigin = new Point(0.15, 1.05),
            Center = new Point(0.15, 1.05),
            RadiusX = 1.1, RadiusY = 1.1,
        };
        g.GradientStops.Add(new GradientStop(Hex("#3A1540"), 0));
        g.GradientStops.Add(new GradientStop(Hex("#1C1136"), 0.5));
        g.GradientStops.Add(new GradientStop(Hex("#0C0A24"), 1));
        return g;
    }

    /// <summary>
    /// Dégradé de l'onglet actif — échantillonné pixel par pixel sur la vidéo (frame 06:44) :
    /// magenta/pourpre à gauche (#58024A) vers bleu profond à droite (#133377), légèrement
    /// relevé en luminosité car la pastille réelle est opaque (le relevé inclut un voile).
    /// </summary>
    public static Brush ActiveTab()
    {
        var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
        g.GradientStops.Add(new GradientStop(Hex("#6B0D5B"), 0));
        g.GradientStops.Add(new GradientStop(Hex("#4A1A66"), 0.45));
        g.GradientStops.Add(new GradientStop(Hex("#173A82"), 1));
        return g;
    }
}
