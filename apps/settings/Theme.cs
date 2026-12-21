using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FuraxSettings;

/// <summary>
/// Palette de la fenêtre « Settings » — couleurs et matières relevées sur la vidéo concept
/// (frames 444 s thème sombre / 456 s thème clair) : verre lavande → rose en clair,
/// bleu nuit → violet avec halo magenta en sombre, onglet central en dégradé magenta → bleu,
/// sélection de la navigation en bleu #1E6FD9.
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

    // ---- textes ----
    public static Brush Text => Solid(Dark ? "#F7F4FF" : "#1B1B22");
    public static Brush TextMuted => Solid(Dark ? "#BDB5D9" : "#5C5970");

    // ---- cartes / lignes ----
    public static Brush Row => Solid(Dark ? "#14FFFFFF" : "#59FFFFFF");
    public static Brush RowHover => Solid(Dark ? "#2EFFFFFF" : "#8CFFFFFF");
    public static Brush RowBorder => Solid(Dark ? "#1FFFFFFF" : "#4DFFFFFF");

    // ---- barre latérale ----
    public static Brush NavSelected => Solid(Dark ? "#26FFFFFF" : "#73FFFFFF");
    public static Brush NavHover => Solid(Dark ? "#14FFFFFF" : "#40FFFFFF");
    public static Brush NavBar => Solid("#1E6FD9");

    // ---- recherche ----
    public static Brush SearchBg => Dark ? Solid("#1FFFFFFF") : Solid("#F2FFFFFF");
    public static Brush SearchBorder => Solid(Dark ? "#33FFFFFF" : "#38000000");

    // ---- glyphes ----
    public static Brush Glyph => Solid(Dark ? "#F5F2FF" : "#25232E");
    public static Brush Chevron => Solid(Dark ? "#CFC8E6" : "#3A3850");

    // ---- onglet central : dégradé magenta → violet → bleu ----
    public static LinearGradientBrush TabGradient()
    {
        var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
        g.GradientStops.Add(new GradientStop(Hex("#D12A93"), 0));
        g.GradientStops.Add(new GradientStop(Hex("#7B3BC9"), 0.5));
        g.GradientStops.Add(new GradientStop(Hex("#2B7CD3"), 1));
        return g;
    }

    // ---- fond translucide de la barre latérale ----
    public static Brush SidebarBackdrop => Solid(Dark ? "#B3100B1F" : "#40FFFFFF");

    /// <summary>
    /// Fond de la fenêtre : dégradé de base + 2 halos (bleu en haut à droite, magenta en bas
    /// à gauche) rendus dans un VisualBrush pour être clippés par le CornerRadius de la fenêtre.
    /// </summary>
    public static VisualBrush Backdrop(double w = 1180, double h = 760)
    {
        var canvas = new Canvas { Width = w, Height = h };

        var baseFill = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
        if (Dark)
        {
            baseFill.GradientStops.Add(new GradientStop(Hex("#1A1330"), 0));
            baseFill.GradientStops.Add(new GradientStop(Hex("#241638"), 0.55));
            baseFill.GradientStops.Add(new GradientStop(Hex("#3B1B3C"), 1));
        }
        else
        {
            baseFill.GradientStops.Add(new GradientStop(Hex("#E6DBFF"), 0));
            baseFill.GradientStops.Add(new GradientStop(Hex("#F1E1F6"), 0.5));
            baseFill.GradientStops.Add(new GradientStop(Hex("#FBE3EC"), 1));
        }
        canvas.Children.Add(new System.Windows.Shapes.Rectangle { Width = w, Height = h, Fill = baseFill });

        // halo bleu/cyan en haut à droite
        var blue = Dark ? Hex("#2C62E8") : Hex("#8FB7FF");
        var haloBlue = new System.Windows.Shapes.Ellipse
        {
            Width = w * 0.75,
            Height = h * 0.9,
            Fill = Radial(blue, Dark ? (byte)0x55 : (byte)0x77),
        };
        Canvas.SetLeft(haloBlue, w * 0.45);
        Canvas.SetTop(haloBlue, -h * 0.5);
        canvas.Children.Add(haloBlue);

        // halo magenta en bas à gauche
        var pink = Dark ? Hex("#D3399A") : Hex("#FF7FC4");
        var haloPink = new System.Windows.Shapes.Ellipse
        {
            Width = w * 0.8,
            Height = h * 0.95,
            Fill = Radial(pink, Dark ? (byte)0x55 : (byte)0x88),
        };
        Canvas.SetLeft(haloPink, -w * 0.3);
        Canvas.SetTop(haloPink, h * 0.35);
        canvas.Children.Add(haloPink);

        return new VisualBrush(canvas)
        {
            Stretch = Stretch.UniformToFill,
            ViewboxUnits = BrushMappingMode.Absolute,
            Viewbox = new Rect(0, 0, w, h),
        };
    }

    private static RadialGradientBrush Radial(Color c, byte alpha)
    {
        var rb = new RadialGradientBrush { GradientOrigin = new Point(0.5, 0.5), Center = new Point(0.5, 0.5), RadiusX = 0.5, RadiusY = 0.5 };
        rb.GradientStops.Add(new GradientStop(Color.FromArgb(alpha, c.R, c.G, c.B), 0));
        rb.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1));
        return rb;
    }
}
