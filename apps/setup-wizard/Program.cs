using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SetupWizard;

/// <summary>
/// Assistant "Windows Setup" maison affiché AVANT le vrai Windows Setup (voir
/// builder/modules/44b-setup-wizard.sh). Reproduit la SÉQUENCE COMPLÈTE d'écrans vue dans
/// la vidéo concept (docs/VIDEO_ANALYSIS.md, 00:09→01:53 : langue, activation, édition,
/// licence, type d'installation, partition, progression, redémarrage) — demande explicite
/// de FuraxDev du 17/12/2026 ("Je veux 100% les mêmes étapes / style", confirmé "100% tous
/// les écrans, même en double" malgré le doublon annoncé avec le vrai Setup qui suit).
///
/// ⚠️ AUCUN de ces écrans ne fait réellement ce qu'il montre : pas de vraie activation, pas
/// de vrai partitionnement, pas de vraie copie de fichiers. C'est un habillage visuel pur,
/// qui se termine toujours par le lancement du VRAI X:\sources\setup.exe (jamais touché),
/// lequel redemande réellement toutes ces informations. Documenté comme tel dans
/// docs/FEATURES.md — jamais présenté comme un remplacement fonctionnel du vrai Setup.
///
/// Mécanisme d'accroche inchangé (winpeshl.ini, voir builder/modules/44b-setup-wizard.sh) :
/// cette app se contente d'exister puis de se terminer, winpeshl.ini enchaîne ensuite sur
/// le vrai setup.exe quoi qu'il arrive (crash, fermeture Alt+F4, fin normale).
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
            Application.Current.Shutdown();
        };

        try
        {
            var window = SetupChrome.BuildWindow(out var host);
            NavigateTo(host, 0);
            app.Run(window);
        }
        catch
        {
            // Échec total (composants de composition WPF absents sous WinPE minimal,
            // risque assumé et documenté) : on se termine sans relancer quoi que ce soit —
            // winpeshl.ini enchaîne sur le vrai setup.exe.
        }
    }

    private static readonly Func<ContentControl, int, UIElement>[] Steps =
    {
        (host, i) => Screens.Language.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.Activate.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.Edition.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.License.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.InstallType.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.Partition.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.Progress.Build(() => NavigateTo(host, i + 1)),
        (host, i) => Screens.Restart.Build(() => Application.Current.Shutdown()),
    };

    private static void NavigateTo(ContentControl host, int index)
    {
        if (index < 0 || index >= Steps.Length)
        {
            Application.Current.Shutdown();
            return;
        }
        host.Content = Steps[index](host, index);
    }
}

/// <summary>Chrome commun à tous les écrans : fond "vagues" plein écran + carte centrale
/// translucide, même esthétique que le reste du projet (apps/oobe-welcome, 45-wallpaper.sh).
/// </summary>
internal static class SetupChrome
{
    public static Window BuildWindow(out ContentControl host)
    {
        var background = LoadEmbeddedImageBrush("wave.jpg");

        var root = new Grid();
        root.Background = (Brush?)background ?? new SolidColorBrush(Color.FromRgb(0x14, 0x10, 0x24));

        host = new ContentControl
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        root.Children.Add(host);

        return new Window
        {
            Content = root,
            WindowStyle = WindowStyle.None,
            WindowState = WindowState.Maximized,
            Topmost = true,
            ResizeMode = ResizeMode.NoResize,
            Title = "Windows 12",
        };
    }

    public static Border Card(double width = 680) => new()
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

    public static TextBlock Eyebrow(string text) => new()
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
        FontSize = 30,
        FontWeight = FontWeights.SemiBold,
        FontFamily = new FontFamily("Segoe UI"),
        Foreground = Brushes.White,
        Margin = new Thickness(0, 0, 0, 12),
        TextWrapping = TextWrapping.Wrap,
    };

    public static TextBlock Body(string text) => new()
    {
        Text = text,
        FontSize = 14,
        FontFamily = new FontFamily("Segoe UI"),
        Foreground = new SolidColorBrush(Color.FromArgb(0xDD, 0xFF, 0xFF, 0xFF)),
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 0, 0, 24),
    };

    public static Button PillButton(string text, bool primary = true, bool enabled = true)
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
            IsEnabled = enabled,
        };

        var template = new ControlTemplate(typeof(Button));
        var borderFactory = new FrameworkElementFactory(typeof(Border));
        borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(999));
        borderFactory.SetValue(Border.BackgroundProperty, primary
            ? new LinearGradientBrush(Color.FromRgb(0xF4, 0x72, 0xB6), Color.FromRgb(0x3B, 0x4E, 0xE0), 0)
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
        var disabledTrigger = new Trigger { Property = Button.IsEnabledProperty, Value = false };
        disabledTrigger.Setters.Add(new Setter(Border.OpacityProperty, 0.45, "Chrome"));
        template.Triggers.Add(disabledTrigger);
        button.Template = template;
        return button;
    }

    /// <summary>Indicateur d'étapes façon vidéo (00:21 : "1 Collecting information /
    /// 2 Installing Windows") — texte + barre de progression pleine largeur.</summary>
    public static StackPanel StepIndicator(string[] steps, int activeIndex)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 24, 0, 0) };
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        for (int i = 0; i < steps.Length; i++)
        {
            row.Children.Add(new TextBlock
            {
                Text = $"{i + 1} {steps[i]}",
                FontSize = 12,
                FontFamily = new FontFamily("Segoe UI"),
                Foreground = i == activeIndex
                    ? Brushes.White
                    : new SolidColorBrush(Color.FromArgb(0x88, 0xFF, 0xFF, 0xFF)),
                Margin = new Thickness(0, 0, 24, 8),
            });
        }
        panel.Children.Add(row);
        panel.Children.Add(new ProgressBar
        {
            Height = 4,
            Minimum = 0,
            Maximum = steps.Length,
            Value = activeIndex + 1,
            Foreground = new LinearGradientBrush(
                Color.FromRgb(0xF4, 0x72, 0xB6), Color.FromRgb(0x3B, 0x4E, 0xE0), 0),
            Background = new SolidColorBrush(Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)),
            BorderThickness = new Thickness(0),
        });
        return panel;
    }

    /// <summary>Carte sélectionnable à bordure dégradée quand sélectionnée (00:39, 00:45).</summary>
    public static Border SelectableCard(UIElement content, bool selected)
    {
        return new Border
        {
            Child = (UIElement)content,
            Padding = new Thickness(20),
            Margin = new Thickness(0, 0, 0, 10),
            CornerRadius = new CornerRadius(12),
            Background = new SolidColorBrush(Color.FromArgb(selected ? (byte)0x22 : (byte)0x11, 0xFF, 0xFF, 0xFF)),
            BorderBrush = selected
                ? new LinearGradientBrush(Color.FromRgb(0xF4, 0x72, 0xB6), Color.FromRgb(0x3B, 0x4E, 0xE0), 0)
                : new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
            BorderThickness = new Thickness(selected ? 2 : 1),
            Cursor = System.Windows.Input.Cursors.Hand,
        };
    }

    public static ImageBrush? LoadEmbeddedImageBrush(string logicalName)
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream? stream = assembly.GetManifestResourceStream(logicalName);
            if (stream is null) return null;
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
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
