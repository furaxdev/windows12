using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FuraxSettings.Pages;

namespace FuraxSettings;

/// <summary>
/// « Settings » — panneau de réglages maison pour Windows 12 Beta, reconstruit au pixel près
/// d'après la fenêtre Paramètres de la vidéo concept (« Windows 12.1 », frames 444 s / 456 s) :
/// fenêtre 1188×776 px, chrome en absolu, icônes et images extraites pixel par pixel de la vidéo
/// (dossier assets/), fond dégradé échantillonné aux 4 coins, onglet dégradé magenta → bleu.
///
/// Ce n'est TOUJOURS PAS le vrai panneau Windows Settings : c'est une app séparée, le vrai
/// Win+I reste intact (voir AboutPage). Les actions de personnalisation (thème, fond d'écran)
/// passent toujours par les vrais appels Win32/registre de NativeMethods.
/// </summary>
public static class Program
{
    internal static string CurrentPage = "system";
    internal static int CurrentTheme = 0; // 0..5 = vignettes de la page Personalization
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
            Width = Chrome.W,
            Height = Chrome.H,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Title = "Settings",
        };
    }

    internal static void ToggleMax(Window w)
    {
        if (w.WindowState == WindowState.Maximized)
        {
            w.WindowState = WindowState.Normal;
            return;
        }
        var wa = SystemParameters.WorkArea;
        w.WindowState = WindowState.Normal;
        w.Left = wa.Left;
        w.Top = wa.Top;
        w.Width = wa.Width;
        w.Height = wa.Height;
    }

    internal static FrameworkElement BuildRoot(Window w)
    {
        var root = new Border
        {
            Width = Chrome.W,
            Height = Chrome.H,
            CornerRadius = new CornerRadius(16),
            BorderThickness = new Thickness(1),
            BorderBrush = Theme.Solid(Theme.Dark ? "#2BFFFFFF" : "#55FFFFFF"),
            Background = Theme.Backdrop(),
            ClipToBounds = true,
        };

        var canvas = new Canvas { Width = Chrome.W, Height = Chrome.H };
        Chrome.TopBar(canvas, w);
        Chrome.Sidebar(canvas);
        BuildPage(canvas);

        root.Child = canvas;
        return root;
    }

    private static void BuildPage(Canvas c)
    {
        switch (CurrentPage)
        {
            case "personalization":
                PersonalizePage.Build(c);
                break;
            case "apps":
                AppsPage.Build(c);
                break;
            case "about":
                AboutPage.Build(c);
                break;
            case "system":
                SystemPage.Build(c);
                break;
            default:
                MorePages.Build(c, CurrentPage);
                break;
        }
    }
}
