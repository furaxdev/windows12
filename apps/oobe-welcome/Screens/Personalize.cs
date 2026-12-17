using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using OobeWelcome.Native;

namespace OobeWelcome.Screens;

/// <summary>Écran "Personalize your device" — thème clair/sombre, couleur d'accent, grille
/// de fonds d'écran (voir docs/VIDEO_ANALYSIS.md, "04:00 — Personalize your device").
/// Contrairement à l'écran Welcome (purement informatif), celui-ci applique RÉELLEMENT les
/// choix en live via NativeMethods (registre + SystemParametersInfo), pas juste visuel.</summary>
internal static class Personalize
{
    private static readonly (string Name, byte R, byte G, byte B)[] AccentChoices =
    {
        ("Violet", 0xA7, 0x8B, 0xFA),
        ("Magenta", 0xF4, 0x72, 0xB6),
        ("Bleu nuit", 0x3B, 0x4E, 0xE0),
        ("Turquoise", 0x2D, 0xD4, 0xBF),
    };

    public static UIElement Build(System.Action onNext)
    {
        var card = OobeChrome.Card(width: 760);
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("PERSONNALISER TON APPAREIL"));
        stack.Children.Add(OobeChrome.Title("Fais-le tien"));
        stack.Children.Add(OobeChrome.Body(
            "Ces réglages s'appliquent tout de suite — pas juste un aperçu."));

        // --- Thème clair/sombre ---
        stack.Children.Add(new TextBlock
        {
            Text = "Thème",
            Foreground = Brushes.White,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 8),
        });
        var themeRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 24) };
        var darkSwatch = ThemeSwatch("Sombre", isDark: true);
        var lightSwatch = ThemeSwatch("Clair", isDark: false);
        darkSwatch.Click += (_, _) => { NativeMethods.SetDarkMode(true); HighlightSelection(darkSwatch, lightSwatch); };
        lightSwatch.Click += (_, _) => { NativeMethods.SetDarkMode(false); HighlightSelection(lightSwatch, darkSwatch); };
        themeRow.Children.Add(darkSwatch);
        themeRow.Children.Add(lightSwatch);
        stack.Children.Add(themeRow);
        HighlightSelection(darkSwatch, lightSwatch);

        // --- Couleur d'accent ---
        stack.Children.Add(new TextBlock
        {
            Text = "Couleur d'accent",
            Foreground = Brushes.White,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 8),
        });
        var accentRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 24) };
        foreach (var (name, r, g, b) in AccentChoices)
        {
            var swatch = new Border
            {
                Width = 44,
                Height = 44,
                CornerRadius = new CornerRadius(999),
                Background = new SolidColorBrush(Color.FromRgb(r, g, b)),
                Margin = new Thickness(0, 0, 12, 0),
                Cursor = Cursors.Hand,
                ToolTip = name,
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(0),
            };
            swatch.MouseLeftButtonUp += (_, _) => NativeMethods.SetAccentColor(r, g, b);
            accentRow.Children.Add(swatch);
        }
        stack.Children.Add(accentRow);

        // --- Fond d'écran ---
        stack.Children.Add(new TextBlock
        {
            Text = "Fond d'écran",
            Foreground = Brushes.White,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 8),
        });
        var wallpaperGrid = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 28) };
        for (int i = 0; i < WallpaperAssets.LogicalNames.Length; i++)
        {
            var logicalName = WallpaperAssets.LogicalNames[i];
            var brush = WallpaperAssets.LoadBrush(logicalName);
            var thumb = new Border
            {
                Width = 140,
                Height = 80,
                CornerRadius = new CornerRadius(8),
                Background = (Brush?)brush ?? Brushes.DimGray,
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = Cursors.Hand,
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(0),
            };
            thumb.MouseLeftButtonUp += (_, _) =>
            {
                // Aperçu EN DIRECT de la fenêtre (vidéo 04:03), en plus du vrai fond
                // d'écran Windows appliqué via SystemParametersInfo ci-dessous.
                if (brush is not null) OobeChrome.SetPreviewBackground(brush);
                var path = NativeMethods.ExtractEmbeddedImage(logicalName);
                if (path is not null) NativeMethods.SetWallpaper(path);
                foreach (var child in wallpaperGrid.Children)
                {
                    if (child is Border b2) b2.BorderThickness = new Thickness(0);
                }
                thumb.BorderThickness = new Thickness(3);
            };
            wallpaperGrid.Children.Add(thumb);
        }
        stack.Children.Add(wallpaperGrid);

        // --- Police d'écriture [Liste] ---
        stack.Children.Add(new TextBlock
        {
            Text = "Police d'écriture",
            Foreground = Brushes.White,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 8),
        });
        var fontCombo = new ComboBox
        {
            Width = 260,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 24),
        };
        fontCombo.Items.Add("Segoe UI (par défaut)");
        fontCombo.Items.Add("Inter");
        fontCombo.Items.Add("Manrope");
        fontCombo.SelectedIndex = 0;
        fontCombo.SelectionChanged += (_, _) =>
        {
            var choice = fontCombo.SelectedItem as string;
            NativeMethods.SetSystemFontSubstitute(choice switch
            {
                "Inter" => "Inter",
                "Manrope" => "Manrope",
                _ => null,
            });
        };
        stack.Children.Add(fontCombo);

        var nextButton = OobeChrome.PillButton("Suivant");
        nextButton.Click += (_, _) => onNext();
        stack.Children.Add(nextButton);

        card.Child = stack;
        return card;
    }

    private static Button ThemeSwatch(string label, bool isDark)
    {
        var button = OobeChrome.PillButton(label, primary: false);
        button.Margin = new Thickness(0, 0, 12, 0);
        return button;
    }

    private static void HighlightSelection(Button selected, Button other)
    {
        selected.Opacity = 1.0;
        other.Opacity = 0.6;
    }
}
