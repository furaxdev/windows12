using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using FuraxSettings.Native;

namespace FuraxSettings.Pages;

/// <summary>
/// Page « Personalization » — calquée au pixel sur la frame 456 s de la vidéo :
/// titre à (336,103) taille 40, aperçu du bureau (347,178) 332×189 bordure noire 4 px,
/// « Select a theme to apply » à (707,162), 6 vignettes 128×72 (x 707/849/991, y 209/296),
/// puis les 4 lignes 824×88 à y 401/497/593/689 (icônes = crops de la vidéo).
/// </summary>
internal static class PersonalizePage
{
    /// <summary>Thème associé à chaque vignette (sombre ? + fond d'écran réel appliqué).</summary>
    private static readonly (bool Dark, string Wallpaper)[] Themes =
    {
        (true, "wallpaper-0-primary.jpg"),
        (false, "wallpaper-4-lavender-rose.jpg"),
        (false, "wallpaper-2-teal-violet.jpg"),
        (true, "wallpaper-3-indigo-rose.jpg"),
        (true, "wallpaper-1-blue-magenta.jpg"),
        (false, "wallpaper-4-lavender-rose.jpg"),
    };

    public static void Build(Canvas c)
    {
        Chrome.Title(c, "Personalization");

        // aperçu du bureau (crop exact de la vidéo, bordure noire 4 px rayon 16)
        var preview = new Border
        {
            Width = 332,
            Height = 189,
            CornerRadius = new CornerRadius(16),
            BorderBrush = Brushes.Black,
            BorderThickness = new Thickness(4),
            Child = new Image { Source = Assets.Get("preview_light.png"), Stretch = Stretch.Fill },
        };
        Canvas.SetLeft(preview, 347);
        Canvas.SetTop(preview, 178);
        c.Children.Add(preview);

        c.Children.Add(Chrome.Text("Select a theme to apply", 707, 162, 22, Theme.Text));

        // 6 vignettes de thèmes (crops 128×72 de la vidéo)
        for (var i = 0; i < 6; i++)
        {
            double x = 707 + (i % 3) * 142;
            double y = 209 + (i / 3) * 87;

            var img = new Image
            {
                Source = Assets.Get($"theme_{i + 1}.png"),
                Width = 128,
                Height = 72,
                Stretch = Stretch.Fill,
                Cursor = Cursors.Hand,
            };
            Canvas.SetLeft(img, x);
            Canvas.SetTop(img, y);
            var index = i;
            img.MouseLeftButtonUp += (_, _) => ApplyTheme(index);
            c.Children.Add(img);

            if (i == Program.CurrentTheme)
            {
                var sel = new Border
                {
                    Width = 128,
                    Height = 72,
                    CornerRadius = new CornerRadius(10),
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(2),
                    IsHitTestVisible = false,
                };
                Canvas.SetLeft(sel, x);
                Canvas.SetTop(sel, y);
                c.Children.Add(sel);
            }
        }

        // lignes (mêmes coordonnées que la vidéo)
        Chrome.Row(c, 401, "row_background.png", "Background", "Background image, color, slideshow");
        Chrome.Row(c, 497, "row_colors.png", "Colors", "Accent color, transparency effects color theme");
        Chrome.Row(c, 593, "row_themes.png", "Themes", "Install, create, manage");
        Chrome.Row(c, 689, "row_lockscreen.png", "Lock screen", "Lock screen apps, animations");
    }

    private static void ApplyTheme(int index)
    {
        if (index < 0 || index >= Themes.Length)
        {
            return;
        }
        var (dark, wallpaper) = Themes[index];
        Theme.Dark = dark;
        Program.CurrentTheme = index;
        try { NativeMethods.SetDarkMode(dark); } catch { /* non bloquant */ }
        var path = NativeMethods.ExtractEmbeddedImage(wallpaper);
        if (path is not null) NativeMethods.SetWallpaper(path);
        Program.Rebuild();
    }
}
