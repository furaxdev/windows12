using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using FuraxSettings.Native;

namespace FuraxSettings.Pages;

/// <summary>
/// Page « Personalization » — reprise de la frame 456 s de la vidéo : aperçu du bureau à
/// gauche, « Select a theme to apply » (grille de 6 thèmes) à droite, puis les lignes
/// Background / Colors / Themes / Lock screen (dépliables : fonds d'écran, mode + accents).
/// Les contrôles restent de vrais appels Win32/registre (NativeMethods).
/// </summary>
internal static class PersonalizePage
{
    private static readonly (string Name, byte R, byte G, byte B)[] AccentChoices =
    {
        ("Violet", 0xA7, 0x8B, 0xFA),
        ("Magenta", 0xF4, 0x72, 0xB6),
        ("Bleu nuit", 0x3B, 0x4E, 0xE0),
        ("Turquoise", 0x2D, 0xD4, 0xBF),
    };

    /// <summary>Les 6 thèmes de la vidéo : (nom, sombre ?, fond d'écran).</summary>
    private static readonly (string Name, bool Dark, string Wallpaper)[] ThemesList =
    {
        ("Twilight",  true,  "wallpaper-0-primary.jpg"),
        ("Blossom",   false, "wallpaper-4-lavender-rose.jpg"),
        ("Deep teal", false, "wallpaper-2-teal-violet.jpg"),
        ("Dusk",      true,  "wallpaper-3-indigo-rose.jpg"),
        ("Violet",    false, "wallpaper-1-blue-magenta.jpg"),
        ("Ocean",     true,  "wallpaper-2-teal-violet.jpg"),
    };

    public static UIElement Build()
    {
        var stack = new StackPanel { MaxWidth = 780 };
        stack.Children.Add(Chrome.PageTitle("Personalization"));

        // ---- haut : aperçu du bureau + « Select a theme to apply » ----
        var top = new Grid { Margin = new Thickness(0, 0, 0, 14) };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        top.Children.Add(PreviewCard());

        var themePanel = new StackPanel { Margin = new Thickness(22, 4, 0, 0) };
        themePanel.Children.Add(new TextBlock { Text = "Select a theme to apply", FontSize = 14, Foreground = Theme.Text, Margin = new Thickness(2, 0, 0, 8) });
        themePanel.Children.Add(ThemeGrid());
        Grid.SetColumn(themePanel, 1);
        top.Children.Add(themePanel);

        stack.Children.Add(top);

        // ---- lignes ----
        stack.Children.Add(Chrome.Expandable("E8B9", "Background", "Background image, color, slideshow", BackgroundPanel()));
        stack.Children.Add(Chrome.Expandable("E790", "Colors", "Accent color, transparency effects, color theme", ColorsPanel()));
        stack.Children.Add(Chrome.Expandable("E771", "Themes", "Install, create, manage", ThemeGrid(wrap: true)));
        stack.Children.Add(Chrome.Row("E72E", "Lock screen", "Lock screen apps, animations"));

        return stack;
    }

    // ------------------------------------------------------------------ aperçu

    private static FrameworkElement PreviewCard()
    {
        var card = new Border
        {
            Width = 332,
            Height = 204,
            CornerRadius = new CornerRadius(12),
            BorderBrush = Theme.Glyph,
            BorderThickness = new Thickness(2),
            Background = WallpaperAssets.Thumb(Program.CurrentWallpaper),
            ClipToBounds = true,
        };

        var canvas = new Canvas { Width = 328, Height = 200 };

        // mini-fenêtre (comme l'aperçu de la vidéo)
        var mini = new Border
        {
            Width = 104,
            Height = 76,
            CornerRadius = new CornerRadius(6),
            Background = Theme.Dark ? Theme.Solid("#4DFFFFFF") : Theme.Solid("#E6FFFFFF"),
            BorderBrush = Theme.Solid("#33FFFFFF"),
            BorderThickness = new Thickness(1),
        };
        var miniStack = new StackPanel { Margin = new Thickness(10, 10, 10, 0) };
        foreach (var width in new[] { 52.0, 44.0, 34.0 })
        {
            miniStack.Children.Add(new Border
            {
                Height = 3.5,
                Width = width,
                CornerRadius = new CornerRadius(2),
                Background = Theme.Dark ? Theme.Solid("#B3FFFFFF") : Theme.Solid("#661B1B22"),
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 0, 0, 6),
            });
        }
        miniStack.Children.Add(new Border
        {
            Height = 12,
            Width = 34,
            CornerRadius = new CornerRadius(6),
            Background = Theme.TabGradient(),
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 6, 0, 0),
        });
        mini.Child = miniStack;
        Canvas.SetLeft(mini, 100);
        Canvas.SetTop(mini, 34);
        canvas.Children.Add(mini);

        // mini-barre des tâches (4 pilules)
        for (var i = 0; i < 4; i++)
        {
            var pill = new Border
            {
                Width = 38,
                Height = 9,
                CornerRadius = new CornerRadius(4),
                Background = Theme.Solid("#E6FFFFFF"),
            };
            Canvas.SetLeft(pill, 62 + i * 44);
            Canvas.SetTop(pill, 180);
            canvas.Children.Add(pill);
        }

        card.Child = canvas;
        return card;
    }

    // ------------------------------------------------------------------ thèmes

    private static FrameworkElement ThemeGrid(bool wrap = false)
    {
        var grid = new UniformGrid { Columns = wrap ? 4 : 3 };

        foreach (var (name, dark, wallpaper) in ThemesList)
        {
            var selected = Theme.Dark == dark && Program.CurrentWallpaper == wallpaper;
            var thumb = new Border
            {
                Width = wrap ? 118 : 148,
                Height = wrap ? 66 : 80,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(2),
                BorderBrush = selected ? Brushes.White : Theme.RowBorder,
                Background = WallpaperAssets.Thumb(wallpaper),
                Cursor = Cursors.Hand,
                Margin = new Thickness(0, 0, 10, 10),
                ToolTip = name,
                ClipToBounds = true,
            };
            var inner = new Grid();
            inner.Children.Add(new Border
            {
                Background = dark ? Theme.Solid("#59000000") : Theme.Solid("#26FFFFFF"),
            });
            inner.Children.Add(new Border
            {
                Width = 46,
                Height = 28,
                CornerRadius = new CornerRadius(4),
                Background = Theme.Solid("#D9FFFFFF"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            });
            thumb.Child = inner;
            var captured = (wallpaper, dark);
            thumb.MouseLeftButtonUp += (_, _) => ApplyTheme(captured.wallpaper, captured.dark);
            grid.Children.Add(thumb);
        }

        return grid;
    }

    private static void ApplyTheme(string wallpaper, bool dark)
    {
        Theme.Dark = dark;
        Program.CurrentWallpaper = wallpaper;
        try { NativeMethods.SetDarkMode(dark); } catch { }
        var path = NativeMethods.ExtractEmbeddedImage(wallpaper);
        if (path is not null) NativeMethods.SetWallpaper(path);
        Program.Rebuild();
    }

    // ------------------------------------------------------------------ panneaux dépliables

    private static UIElement BackgroundPanel()
    {
        var wrap = new WrapPanel();
        foreach (var logicalName in WallpaperAssets.LogicalNames)
        {
            var thumb = new Border
            {
                Width = 118,
                Height = 66,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(2),
                BorderBrush = Program.CurrentWallpaper == logicalName ? Brushes.White : Theme.RowBorder,
                Background = WallpaperAssets.Thumb(logicalName),
                Margin = new Thickness(0, 0, 10, 10),
                Cursor = Cursors.Hand,
            };
            var name = logicalName;
            thumb.MouseLeftButtonUp += (_, _) =>
            {
                Program.CurrentWallpaper = name;
                var path = NativeMethods.ExtractEmbeddedImage(name);
                if (path is not null) NativeMethods.SetWallpaper(path);
                Program.Rebuild();
            };
            wrap.Children.Add(thumb);
        }
        return wrap;
    }

    private static UIElement ColorsPanel()
    {
        var panel = new StackPanel();

        panel.Children.Add(new TextBlock { Text = "Choose your mode", FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 0, 0, 8) });
        var modes = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 16) };
        modes.Children.Add(ModePill("Dark", Theme.Dark, () =>
        {
            Theme.Dark = true;
            try { NativeMethods.SetDarkMode(true); } catch { }
            Program.Rebuild();
        }));
        modes.Children.Add(ModePill("Light", !Theme.Dark, () =>
        {
            Theme.Dark = false;
            try { NativeMethods.SetDarkMode(false); } catch { }
            Program.Rebuild();
        }));
        panel.Children.Add(modes);

        panel.Children.Add(new TextBlock { Text = "Accent color", FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 0, 0, 8) });
        var accents = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var (name, r, g, b) in AccentChoices)
        {
            var swatch = new Border
            {
                Width = 32,
                Height = 32,
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromRgb(r, g, b)),
                Margin = new Thickness(0, 0, 12, 0),
                Cursor = Cursors.Hand,
                ToolTip = name,
            };
            swatch.MouseLeftButtonUp += (_, _) => NativeMethods.SetAccentColor(r, g, b);
            accents.Children.Add(swatch);
        }
        panel.Children.Add(accents);
        return panel;
    }

    private static Border ModePill(string label, bool selected, Action onClick)
    {
        var pill = new Border
        {
            CornerRadius = new CornerRadius(999),
            Background = selected ? Theme.TabGradient() : Theme.Solid("#22FFFFFF"),
            Padding = new Thickness(18, 7, 18, 7),
            Margin = new Thickness(0, 0, 10, 0),
            Cursor = Cursors.Hand,
            Child = new TextBlock { Text = label, FontSize = 13, Foreground = Brushes.White, FontWeight = selected ? FontWeights.SemiBold : FontWeights.Normal },
        };
        pill.MouseLeftButtonUp += (_, _) => onClick();
        return pill;
    }
}
