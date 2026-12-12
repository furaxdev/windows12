using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OobeWelcome.Native;

namespace OobeWelcome;

/// <summary>
/// Notre propre écran "OOBE" — affiché une seule fois au premier login (RunOnce, voir
/// builder/modules/48f-oobe-welcome-experimental.sh), juste APRÈS que le vrai OOBE Windows
/// (CloudExperienceHost/oobe.exe, signé Microsoft, jamais touché) a été rendu invisible par
/// autounattend.xml (compte local auto-créé, écrans Online Account/OEM/Wi-Fi sautés — voir
/// assets/unattend/autounattend.xml). Du point de vue de l'utilisateur, c'est CETTE fenêtre
/// qui fait office d'accueil/configuration — mais techniquement le vrai Windows et son vrai
/// OOBE ont déjà entièrement terminé avant que cette app ne démarre. Jamais un patch du
/// composant système, toujours une app séparée qui s'exécute après coup.
///
/// Demande explicite de FuraxDev (12/12/2026) : "on modifie le OBBE.exe ! pour add des
/// étapes / styliser" — refusé pour le vrai binaire (CONCEPT ONLY, mêmes raisons que
/// setup.exe/SetupPlatform.exe : composant signé, non testable ici, risque réel), accepté
/// sous cette forme (notre propre app, jamais un patch).
/// </summary>
public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        app.DispatcherUnhandledException += (_, e) =>
        {
            // Non-fatal : cette fenêtre est un confort, jamais une étape bloquante pour
            // l'utilisateur. On ferme proprement en cas de crash.
            e.Handled = true;
            Application.Current.Shutdown();
        };

        var window = OobeChrome.BuildWindow(out var host);
        host.Content = Screens.Welcome.Build(() => host.Content = Screens.Personalize.Build(
            () => host.Content = Screens.ThankYou.Build(() => Application.Current.Shutdown())));

        app.Run(window);
    }
}

/// <summary>Chrome commun à tous les écrans : fond plein écran + carte centrale translucide,
/// même esthétique "vagues" que le reste du projet (cf. apps/setup-wizard, 45-wallpaper.sh).
/// </summary>
internal static class OobeChrome
{
    public static Window BuildWindow(out ContentControl host)
    {
        var background = WallpaperAssets.LoadBrush("wallpaper-0-primary.jpg");

        var root = new Grid();
        root.Background = (Brush?)background ?? new SolidColorBrush(Color.FromRgb(0x14, 0x10, 0x24));

        host = new ContentControl
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        root.Children.Add(host);

        var window = new Window
        {
            Content = root,
            WindowStyle = WindowStyle.None,
            WindowState = WindowState.Maximized,
            Topmost = true,
            ResizeMode = ResizeMode.NoResize,
            Title = "Windows 12",
        };
        return window;
    }

    public static Border Card(double width = 640)
    {
        return new Border
        {
            Width = width,
            Background = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(40),
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Colors.Black,
                Opacity = 0.35,
                BlurRadius = 40,
                ShadowDepth = 0,
            },
        };
    }

    public static TextBlock Header(string text) => new()
    {
        Text = text,
        FontSize = 15,
        FontWeight = FontWeights.SemiBold,
        FontFamily = new FontFamily("Segoe UI"),
        Foreground = new SolidColorBrush(Color.FromArgb(0xCC, 0xFF, 0xFF, 0xFF)),
        Margin = new Thickness(0, 0, 0, 20),
    };

    public static TextBlock Title(string text) => new()
    {
        Text = text,
        FontSize = 32,
        FontWeight = FontWeights.SemiBold,
        FontFamily = new FontFamily("Segoe UI"),
        Foreground = Brushes.White,
        Margin = new Thickness(0, 0, 0, 12),
        TextWrapping = TextWrapping.Wrap,
    };

    public static TextBlock Body(string text) => new()
    {
        Text = text,
        FontSize = 15,
        FontFamily = new FontFamily("Segoe UI"),
        Foreground = new SolidColorBrush(Color.FromArgb(0xDD, 0xFF, 0xFF, 0xFF)),
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 0, 0, 28),
    };

    public static Button PillButton(string text, bool primary = true)
    {
        var button = new Button
        {
            Content = text,
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            Padding = new Thickness(28, 11, 28, 11),
            Cursor = System.Windows.Input.Cursors.Hand,
            HorizontalAlignment = HorizontalAlignment.Right,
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
        var hoverTrigger = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
        hoverTrigger.Setters.Add(new Setter(Border.OpacityProperty, 0.88, "Chrome"));
        template.Triggers.Add(hoverTrigger);
        button.Template = template;
        return button;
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
