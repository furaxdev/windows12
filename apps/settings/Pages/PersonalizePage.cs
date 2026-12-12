using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using FuraxSettings.Native;

namespace FuraxSettings.Pages;

/// <summary>Page "Personnalisation" — mêmes contrôles réels que apps/oobe-welcome (thème,
/// accent, fond d'écran, police d'écriture), regroupés ici pour qu'ils restent accessibles
/// à tout moment après l'OOBE, pas juste une fois au premier login.</summary>
internal static class PersonalizePage
{
    private static readonly (string Name, byte R, byte G, byte B)[] AccentChoices =
    {
        ("Violet", 0xA7, 0x8B, 0xFA),
        ("Magenta", 0xF4, 0x72, 0xB6),
        ("Bleu nuit", 0x3B, 0x4E, 0xE0),
        ("Turquoise", 0x2D, 0xD4, 0xBF),
    };

    public static UIElement Build()
    {
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var stack = new StackPanel();
        stack.Children.Add(SettingsChrome.SectionTitle("Personnalisation"));

        var card = SettingsChrome.Card(width: 760);
        var inner = new StackPanel();

        inner.Children.Add(SettingsChrome.Label("Thème"));
        var themeRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 24) };
        var darkBtn = PillButton("Sombre", false);
        var lightBtn = PillButton("Clair", false);
        darkBtn.Margin = new Thickness(0, 0, 12, 0);
        darkBtn.Click += (_, _) => { NativeMethods.SetDarkMode(true); Highlight(darkBtn, lightBtn); };
        lightBtn.Click += (_, _) => { NativeMethods.SetDarkMode(false); Highlight(lightBtn, darkBtn); };
        themeRow.Children.Add(darkBtn);
        themeRow.Children.Add(lightBtn);
        inner.Children.Add(themeRow);
        Highlight(darkBtn, lightBtn);

        inner.Children.Add(SettingsChrome.Label("Couleur d'accent"));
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
            };
            swatch.MouseLeftButtonUp += (_, _) => NativeMethods.SetAccentColor(r, g, b);
            accentRow.Children.Add(swatch);
        }
        inner.Children.Add(accentRow);

        inner.Children.Add(SettingsChrome.Label("Fond d'écran"));
        var wallpaperGrid = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 24) };
        foreach (var logicalName in WallpaperAssets.LogicalNames)
        {
            var brush = WallpaperAssets.LoadBrush(logicalName);
            var thumb = new Border
            {
                Width = 140,
                Height = 80,
                CornerRadius = new CornerRadius(8),
                Background = (Brush?)brush ?? Brushes.DimGray,
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = Cursors.Hand,
            };
            thumb.MouseLeftButtonUp += (_, _) =>
            {
                var path = NativeMethods.ExtractEmbeddedImage(logicalName);
                if (path is not null) NativeMethods.SetWallpaper(path);
                foreach (var child in wallpaperGrid.Children)
                    if (child is Border b2) b2.BorderThickness = new Thickness(0);
                thumb.BorderBrush = Brushes.White;
                thumb.BorderThickness = new Thickness(3);
            };
            wallpaperGrid.Children.Add(thumb);
        }
        inner.Children.Add(wallpaperGrid);

        inner.Children.Add(SettingsChrome.Label("Police d'écriture"));
        var fontCombo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left };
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
        inner.Children.Add(fontCombo);

        card.Child = inner;
        stack.Children.Add(card);
        scroll.Content = stack;
        return scroll;
    }

    private static Button PillButton(string text, bool primary)
    {
        var button = new Button
        {
            Content = text,
            FontSize = 14,
            Foreground = Brushes.White,
            Padding = new Thickness(22, 9, 22, 9),
            Cursor = Cursors.Hand,
        };
        var template = new ControlTemplate(typeof(Button));
        var borderFactory = new FrameworkElementFactory(typeof(Border));
        borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(999));
        borderFactory.SetValue(Border.BackgroundProperty, primary
            ? new LinearGradientBrush(Color.FromRgb(0xA7, 0x8B, 0xFA), Color.FromRgb(0xF4, 0x72, 0xB6), 0)
            : new SolidColorBrush(Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)));
        borderFactory.Name = "Chrome";
        var contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
        contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        borderFactory.AppendChild(contentFactory);
        template.VisualTree = borderFactory;
        button.Template = template;
        return button;
    }

    private static void Highlight(Button selected, Button other)
    {
        selected.Opacity = 1.0;
        other.Opacity = 0.6;
    }
}
