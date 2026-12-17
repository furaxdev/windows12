using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 04:33-04:51 : "Add a Biometrics" (texte vidéo : "Windows 12.1 have a new
/// Biometric on lock screen, they are Face ID And Fingerprint" — on utilise "Windows
/// Hello", le vrai nom Microsoft, pas "Face ID" qui est une marque Apple). Anneau de
/// progression animé façon scan d'empreinte. ⚠️ 100% VISUEL — AUCUN vrai capteur
/// biométrique n'est utilisé ni configuré ici.</summary>
internal static class Biometrics
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card(560);
        var stack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

        stack.Children.Add(OobeChrome.Header("WINDOWS HELLO"));
        stack.Children.Add(OobeChrome.Title("Configurer la biométrie"));
        stack.Children.Add(OobeChrome.Body(
            "Windows 12 prend en charge la reconnaissance faciale et l'empreinte digitale " +
            "pour déverrouiller votre session plus rapidement et en toute sécurité."));

        var ringHost = new Grid { Width = 140, Height = 140, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 20) };
        var ring = new Ellipse
        {
            Width = 140,
            Height = 140,
            Stroke = new SolidColorBrush(Color.FromRgb(0x2D, 0xD4, 0xBF)),
            StrokeThickness = 6,
            StrokeDashArray = new DoubleCollection { 0, 100 },
        };
        var icon = new TextBlock
        {
            Text = "🖐️",
            FontSize = 48,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var percent = new TextBlock
        {
            Text = "0 %",
            FontSize = 13,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, -24),
        };
        ringHost.Children.Add(ring);
        ringHost.Children.Add(icon);
        ringHost.Children.Add(percent);
        stack.Children.Add(ringHost);

        var skip = OobeChrome.PillButton("Configurer plus tard", primary: false);
        skip.HorizontalAlignment = HorizontalAlignment.Center;
        skip.Click += (_, _) => onNext();
        stack.Children.Add(skip);

        card.Child = stack;

        int progress = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        timer.Tick += (_, _) =>
        {
            progress += 2;
            if (progress >= 100)
            {
                progress = 100;
                timer.Stop();
                onNext();
            }
            double circumference = Math.PI * ring.Width;
            double filled = circumference * progress / 100.0;
            ring.StrokeDashArray = new DoubleCollection { filled / ring.StrokeThickness, 1000 };
            percent.Text = $"{progress} %";
        };
        timer.Start();

        return card;
    }
}
