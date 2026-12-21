using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FuraxSettings.Pages;

namespace FuraxSettings;

/// <summary>
/// « Settings » — panneau de réglages maison pour Windows 12 Beta, refait le 21/12/2026 pour
/// coller à la fenêtre Paramètres de la vidéo concept (« Windows 12.1 », frames 444 s / 456 s) :
/// barre de titre sans bord avec onglet central en dégradé, barre latérale (profil, recherche,
/// 11 catégories), cartes translucides, thèmes clair/sombre.
///
/// Ce n'est TOUJOURS PAS le vrai panneau Windows Settings : c'est une app séparée, le vrai
/// Win+I reste intact (voir AboutPage). Les contrôles de personnalisation (thème, accent,
/// fond d'écran, police) restent les vrais appels Win32/registre de NativeMethods.
/// </summary>
public static class Program
{
    internal static string CurrentPage = "system";
    internal static string CurrentWallpaper = "wallpaper-0-primary.jpg";
    internal static Window? MainWindow;

    [STAThread]
    public static void Main()
    {
        var app = new Application();
        app.DispatcherUnhandledException += (_, e) => e.Handled = true;

        Theme.Dark = true; // la vidéo ouvre Paramètres en thème sombre (frame 444 s)
        var window = BuildWindow();
        MainWindow = window;
        app.Run(window);
    }

    internal static void Navigate(string key)
    {
        CurrentPage = key;
        Rebuild();
    }

    internal static void Rebuild()
    {
        if (MainWindow is not null)
        {
            MainWindow.Content = BuildRoot(MainWindow);
        }
    }

    private static Window BuildWindow()
    {
        return new Window
        {
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ResizeMode = ResizeMode.NoResize,
            Width = 1180,
            Height = 760,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Title = "Settings",
        };
    }

    internal static FrameworkElement BuildRoot(Window w)
    {
        var root = new Border
        {
            CornerRadius = new CornerRadius(16),
            BorderThickness = new Thickness(1),
            BorderBrush = Theme.Solid(Theme.Dark ? "#33FFFFFF" : "#66FFFFFF"),
            Background = Theme.Backdrop(1180, 760),
            ClipToBounds = true,
        };

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        var top = Chrome.TopBar(w);
        Grid.SetRow(top, 0);
        grid.Children.Add(top);

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(248) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var sidebar = new Border
        {
            Background = Theme.SidebarBackdrop,
            CornerRadius = new CornerRadius(0, 0, 16, 0),
            Child = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = Chrome.Sidebar(),
            },
        };
        Grid.SetColumn(sidebar, 0);
        body.Children.Add(sidebar);

        var page = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(34, 2, 28, 20),
            Content = BuildPage(),
        };
        Grid.SetColumn(page, 1);
        body.Children.Add(page);

        Grid.SetRow(body, 1);
        grid.Children.Add(body);

        root.Child = grid;
        return root;
    }

    private static UIElement BuildPage() => CurrentPage switch
    {
        "personalization" => PersonalizePage.Build(),
        "apps" => AppsPage.Build(),
        "about" => AboutPage.Build(),
        "system" => SystemPage.Build(),
        _ => MorePages.Build(CurrentPage),
    };
}

/// <summary>Fonds d'écran embarqués dans l'app (ressources du .csproj) → ImageBrush.</summary>
internal static class WallpaperAssets
{
    public static readonly string[] LogicalNames =
    {
        "wallpaper-0-primary.jpg",
        "wallpaper-1-blue-magenta.jpg",
        "wallpaper-2-teal-violet.jpg",
        "wallpaper-3-indigo-rose.jpg",
        "wallpaper-4-lavender-rose.jpg",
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

    public static Brush Thumb(string logicalName)
    {
        return LoadBrush(logicalName) ?? (Brush)Theme.Solid("#3A3550");
    }
}
