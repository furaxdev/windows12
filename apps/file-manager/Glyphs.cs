using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Windows12Files;

/// <summary>Données de tracé des icônes "trait" monochromes (barre d'outils, chevrons, fenêtre).
/// Volontairement sans arcs (A) pour éviter tout échec de Geometry.Parse — cercles approximés
/// par des polygones.</summary>
internal static class Glyph
{
    public const string Menu = "M3,6 L21,6 M3,12 L21,12 M3,18 L21,18";
    public const string Search = "M9,4 L13,4 L16,7 L16,12 L13,15 L9,15 L6,12 L6,7 Z M15,14 L21,20";
    public const string Plus = "M12,5 L12,19 M5,12 L19,12";
    public const string Close = "M6,6 L18,18 M18,6 L6,18";
    public const string NewFolder = "M3,7 L10,7 L12,9 L21,9 L21,19 L3,19 Z M16,12 L16,17 M13.5,14.5 L18.5,14.5";
    // Vrais ciseaux (2 anneaux octogonaux + 2 lames croisées), pas un X.
    public const string Cut = "M8.2,15.5 L7.5,17 L6,17.7 L4.5,17 L3.8,15.5 L4.5,14 L6,13.3 L7.5,14 Z M8.2,8.5 L7.5,10 L6,10.7 L4.5,10 L3.8,8.5 L4.5,7 L6,6.3 L7.5,7 Z M7.5,14 L20,5 M7.5,10 L20,19";
    public const string Copy = "M9,9 L18,9 L18,20 L9,20 Z M6,15 L6,4 L15,4";
    public const string Paste = "M8,4 L6,4 L6,20 L18,20 L18,4 L16,4 M9,4 L9,2 L15,2 L15,4 Z";
    public const string Rename = "M4,20 L8,20 L20,8 L16,4 L4,16 Z M14,6 L18,10";
    public const string Share = "M12,4 L12,15 M8,8 L12,4 L16,8 M5,12 L5,20 L19,20 L19,12";
    public const string Delete = "M5,7 L19,7 M9,7 L9,4 L15,4 L15,7 M6,7 L7,20 L17,20 L18,7 M10,10 L10,17 M14,10 L14,17";
    public const string Sort = "M4,7 L13,7 M4,12 L11,12 M4,17 L8,17 M17,5 L17,19 M14,16 L17,19 L20,16";
    public const string View = "M4,6 L7,6 M10,6 L20,6 M4,12 L7,12 M10,12 L20,12 M4,18 L7,18 M10,18 L20,18";
    public const string More = "M5,12 L6.5,10.5 L8,12 L6.5,13.5 Z M11,12 L12.5,10.5 L14,12 L12.5,13.5 Z M17,12 L18.5,10.5 L20,12 L18.5,13.5 Z";
    public const string Back = "M15,5 L8,12 L15,19";
    public const string Fwd = "M9,5 L16,12 L9,19";
    public const string Up = "M12,19 L12,5 M6,11 L12,5 L18,11";
    public const string ChevDown = "M6,9 L12,15 L18,9";
    public const string ChevUp = "M6,15 L12,9 L18,15";
    public const string ChevRight = "M9,6 L15,12 L9,18";
    public const string WinMin = "M5,12 L19,12";
    public const string WinMax = "M6,6 L18,6 L18,18 L6,18 Z";
    public const string WinClose = "M6,6 L18,18 M18,6 L6,18";
    public const string ViewList = "M4,6 L7,6 M10,6 L20,6 M4,12 L7,12 M10,12 L20,12 M4,18 L7,18 M10,18 L20,18";
    public const string ViewGrid = "M4,4 L10,4 L10,10 L4,10 Z M14,4 L20,4 L20,10 L14,10 Z M4,14 L10,14 L10,20 L4,20 Z M14,14 L20,14 L20,20 L14,20 Z";
}

/// <summary>Icônes vectorielles remplies (sidebar, étoile d'onglet, fallback de tuile).</summary>
internal static class Glyphs
{
    private static Path Filled(string data, Brush fill, double size)
        => new Path { Data = Geometry.Parse(data), Fill = fill, Stretch = Stretch.Uniform, Width = size, Height = size, VerticalAlignment = VerticalAlignment.Center };

    public static UIElement Star(double size, Brush fill)
        => Filled("M12,2 L15,9 L22,9.5 L16.5,14 L18.5,21 L12,17 L5.5,21 L7.5,14 L2,9.5 L9,9 Z", fill, size);

    public static UIElement FolderMini() => Filled("M3,6 L10,6 L12,8 L21,8 L21,19 L3,19 Z", Theme.Violet, 20);

    public static FrameworkElement FolderColored(Color c, double size)
    {
        var grid = new Grid { Width = size, Height = size };
        grid.Children.Add(Filled("M3,6 L10,6 L12,8 L21,8 L21,19 L3,19 Z", new SolidColorBrush(c), size));
        return grid;
    }

    public static UIElement Bookmark() => Filled("M7,3 L17,3 L17,21 L12,16 L7,21 Z", Theme.TextMuted, 16);
    public static UIElement Cloud() => Filled("M6,18 L18,18 L18,14 L16,11 L13,10 L10,11 L8,13 L6,14 Z", Theme.Solid("#5B9CFF"), 18);
    public static UIElement Pc() => Filled("M3,5 L21,5 L21,15 L3,15 Z M9,19 L15,19 L14,16 L10,16 Z", Theme.Solid("#9DB0FF"), 18);
    public static UIElement Trash() => Filled("M5,7 L19,7 L17,20 L7,20 Z M9,7 L9,4 L15,4 L15,7", Theme.Solid("#C9BEE4"), 18);
    public static UIElement Tag() => Filled("M3,11 L11,3 L21,3 L21,13 L13,21 Z", Theme.Red, 16);
    public static UIElement Pin() => Filled("M9,3 L15,3 L14,10 L17,13 L7,13 L10,10 Z M12,13 L12,20", Theme.Magenta, 18);
    public static UIElement Recent() => Filled("M6,3 L14,3 L18,7 L18,21 L6,21 Z", Theme.Violet, 18);
    public static UIElement Drive() => Filled("M6,8 L18,8 L20,14 L4,14 Z M4,14 L20,14 L20,18 L4,18 Z", Theme.Solid("#B9AECF"), 26);
}
