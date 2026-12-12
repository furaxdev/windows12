using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FuraxSettings.Pages;

namespace FuraxSettings;

/// <summary>
/// "Furax Settings" — notre propre panneau de réglages, visuellement restylé façon vidéo
/// concept (fond vagues, cartes translucides, dégradés), à la place de restyler le VRAI
/// SystemSettings.exe (composant signé Microsoft, refusé pour les mêmes raisons que
/// setup.exe/oobe.exe : non testable ici, risque de casser l'accès aux vrais réglages
/// réseau/comptes/mises à jour sur une vraie machine). Le vrai Win+I reste totalement
/// intact et accessible à côté — cette app ne l'intercepte ni ne le remplace.
///
/// Demande explicite de FuraxDev (12/12/2026) : "faut faire les settings (Win+I)
/// personnalisé" -> "je parle de Paramètres Windows je veux le restyler" -> accepté sous
/// cette forme (app séparée), refusé sous la forme "on modifie le SETTINGS.EXE".
/// </summary>
public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        app.DispatcherUnhandledException += (_, e) =>
        {
            e.Handled = true;
        };

        var window = BuildWindow();
        app.Run(window);
    }

    private static Window BuildWindow()
    {
        var background = WallpaperAssets.LoadBrush("wallpaper-0-primary.jpg");

        var root = new Grid();
        root.Background = (Brush?)background ?? new SolidColorBrush(Color.FromRgb(0x14, 0x10, 0x24));
        // Voile sombre semi-transparent par-dessus le fond, pour garder le texte lisible
        // quel que soit le fond choisi (contrairement à l'OOBE qui n'affiche qu'une carte
        // centrale, ici la fenêtre est pleine largeur avec une nav latérale).
        root.Children.Add(new Border { Background = new SolidColorBrush(Color.FromArgb(0x88, 0x00, 0x00, 0x00)) });

        var layout = new Grid();
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(260) });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        root.Children.Add(layout);

        var nav = BuildNav(out var navList);
        Grid.SetColumn(nav, 0);
        layout.Children.Add(nav);

        var contentHost = new ContentControl { Margin = new Thickness(40) };
        Grid.SetColumn(contentHost, 1);
        layout.Children.Add(contentHost);

        void ShowPage(string key)
        {
            contentHost.Content = key switch
            {
                "personalize" => PersonalizePage.Build(),
                "apps" => AppsPage.Build(),
                "about" => AboutPage.Build(),
                _ => PersonalizePage.Build(),
            };
        }

        navList.SelectionChanged += (_, _) =>
        {
            if (navList.SelectedItem is ListBoxItem item && item.Tag is string key)
                ShowPage(key);
        };
        navList.SelectedIndex = 0;
        ShowPage("personalize");

        return new Window
        {
            Content = root,
            Title = "Paramètres — Windows 12 Beta",
            Width = 1100,
            Height = 720,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Background = Brushes.Black,
        };
    }

    private static Border BuildNav(out ListBox navList)
    {
        var panel = new StackPanel { Margin = new Thickness(24, 32, 16, 0) };

        var title = new TextBlock
        {
            Text = "Paramètres",
            FontSize = 26,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            Margin = new Thickness(4, 0, 0, 24),
        };
        panel.Children.Add(title);

        navList = new ListBox { Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
        AddNavItem(navList, "🎨  Personnalisation", "personalize");
        AddNavItem(navList, "🧩  Applications Furax", "apps");
        AddNavItem(navList, "ℹ️  À propos", "about");
        panel.Children.Add(navList);

        return new Border
        {
            Background = new SolidColorBrush(Color.FromArgb(0x40, 0x00, 0x00, 0x00)),
            Child = panel,
        };
    }

    private static void AddNavItem(ListBox list, string text, string tag)
    {
        var item = new ListBoxItem
        {
            Content = text,
            Tag = tag,
            Padding = new Thickness(14, 12, 14, 12),
            Margin = new Thickness(0, 0, 0, 6),
            FontSize = 15,
            Foreground = Brushes.White,
            Background = Brushes.Transparent,
        };
        list.Items.Add(item);
    }
}

internal static class WallpaperAssets
{
    public static readonly string[] LogicalNames =
    {
        "wallpaper-0-primary.jpg",
        "wallpaper-1-blue-magenta.jpg",
        "wallpaper-2-teal-violet.jpg",
        "wallpaper-3-indigo-rose.jpg",
    };

    public static ImageBrush? LoadBrush(string logicalName)
    {
        try
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream(logicalName);
            if (stream is null) return null;
            var bitmap = new System.Windows.Media.Imaging.BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
            return new ImageBrush(bitmap) { Stretch = Stretch.UniformToFill };
        }
        catch
        {
            return null;
        }
    }
}

internal static class SettingsChrome
{
    public static Border Card(double width = 640)
    {
        return new Border
        {
            Width = width,
            Background = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(32),
            Margin = new Thickness(0, 0, 0, 20),
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Colors.Black,
                Opacity = 0.3,
                BlurRadius = 30,
                ShadowDepth = 0,
            },
        };
    }

    public static TextBlock SectionTitle(string text) => new()
    {
        Text = text,
        FontSize = 28,
        FontWeight = FontWeights.SemiBold,
        Foreground = Brushes.White,
        Margin = new Thickness(0, 0, 0, 20),
    };

    public static TextBlock Label(string text) => new()
    {
        Text = text,
        Foreground = Brushes.White,
        FontWeight = FontWeights.SemiBold,
        Margin = new Thickness(0, 0, 0, 8),
    };
}
