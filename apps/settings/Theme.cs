using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FuraxSettings;

/// <summary>
/// Palette + fond de la fenêtre « Settings », échantillonnés directement sur la vidéo concept
/// (frames 444 s thème sombre / 456 s thème clair) : fond = dégradé bilinéaire des 4 coins,
/// carte = blanc 30 % (clair) / 5 % (sombre), texte noir franc (clair) / blanc (sombre),
/// onglet central = dégradé magenta → bleu relevé toutes les ~43 px sur la vidéo.
/// </summary>
internal static class Theme
{
    public static bool Dark { get; set; }

    public static Color Hex(string hex) => (Color)ColorConverter.ConvertFromString(hex);

    public static SolidColorBrush Solid(string hex)
    {
        var c = Hex(hex);
        return new SolidColorBrush(c);
    }

    // ---- textes (échantillonnés : noir franc en clair, blanc en sombre) ----
    public static Brush Text => Solid(Dark ? "#F1EDFF" : "#12121A");
    public static Brush TextMuted => Solid(Dark ? "#A9A2C6" : "#33333F");

    // ---- cartes : blanc ~30 % en clair (224/210/252 posé sur 208/192/244), ~5 % en sombre ----
    public static Brush Card => Solid(Dark ? "#0DFFFFFF" : "#4DFFFFFF");
    public static Brush CardHover => Solid(Dark ? "#1FFFFFFF" : "#73FFFFFF");
    public static Brush CardBorder => Solid(Dark ? "#14FFFFFF" : "#33FFFFFF");

    // ---- sélection nav (234/221/252 sur fond 208/192/244 → blanc 55 %) ----
    public static Brush NavSelected => Solid(Dark ? "#1CFFFFFF" : "#8CFFFFFF");

    // ---- recherche (blanche en clair) ----
    public static Brush SearchBg => Dark ? Solid("#12FFFFFF") : Solid("#FFFFFFFF");

    // ---- dégradé de l'onglet central (relevé sur la vidéo toutes les ~43 px) ----
    public static LinearGradientBrush TabGradient()
    {
        var g = new LinearGradientBrush { StartPoint = new Point(0, 0.5), EndPoint = new Point(1, 0.5) };
        g.GradientStops.Add(new GradientStop(Hex("#CB2A94"), 0));
        g.GradientStops.Add(new GradientStop(Hex("#B93AA4"), 0.17));
        g.GradientStops.Add(new GradientStop(Hex("#9E4EB9"), 0.35));
        g.GradientStops.Add(new GradientStop(Hex("#8762CB"), 0.52));
        g.GradientStops.Add(new GradientStop(Hex("#6A74DD"), 0.70));
        g.GradientStops.Add(new GradientStop(Hex("#5285F0"), 0.87));
        g.GradientStops.Add(new GradientStop(Hex("#448CF8"), 1));
        return g;
    }

    /// <summary>Fond de fenêtre : dégradé bilinéaire des 4 coins relevés sur la vidéo.</summary>
    public static ImageBrush Backdrop()
    {
        var (tl, tr, bl, br) = Dark
            ? ((0x0B, 0x00, 0x2C), (0x06, 0x1A, 0x42), (0x47, 0x00, 0x31), (0x18, 0x00, 0x2B))
            : ((0xD1, 0xC0, 0xFD), (0x96, 0xBB, 0xFE), (0xF1, 0x85, 0xC4), (0xE3, 0xCF, 0xFA));

        var bmp = new WriteableBitmap(2, 2, 96, 96, PixelFormats.Bgra32, null);
        var px = new byte[16];
        Write(px, 0, tl);
        Write(px, 4, tr);
        Write(px, 8, bl);
        Write(px, 12, br);
        bmp.WritePixels(new Int32Rect(0, 0, 2, 2), px, 8, 0);
        bmp.Freeze();
        return new ImageBrush(bmp) { Stretch = Stretch.Fill };
    }

    private static void Write(byte[] px, int offset, (int r, int g, int b) c)
    {
        px[offset] = (byte)c.b;
        px[offset + 1] = (byte)c.g;
        px[offset + 2] = (byte)c.r;
        px[offset + 3] = 255;
    }
}
