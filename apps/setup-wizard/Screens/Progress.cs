using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace SetupWizard.Screens;

/// <summary>Vidéo 01:00 : "Installing Windows", checklist 5 étapes avec icône par phase.
/// La progression est SIMULÉE par un minuteur (aucune vraie copie/installation n'a lieu
/// ici) — c'est uniquement un habillage visuel avant que le vrai setup.exe ne fasse le
/// vrai travail juste après.</summary>
internal static class Progress
{
    private static readonly (string Label, string Icon)[] Steps =
    {
        ("Copie des fichiers Windows", "📁"),
        ("Extraction des fichiers", "⚙️"),
        ("Installation des fonctionnalités", "⬇️"),
        ("Installation des mises à jour", "💽"),
        ("Finalisation", "✅"),
    };

    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Installation de Windows 12"));
        stack.Children.Add(SetupChrome.Body("Un instant, préparation de votre installation..."));

        var rows = new TextBlock[Steps.Length];
        var checks = new TextBlock[Steps.Length];
        for (int i = 0; i < Steps.Length; i++)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 14) };
            row.Children.Add(new TextBlock { Text = Steps[i].Icon, FontSize = 20, Margin = new Thickness(0, 0, 14, 0) });
            var label = new TextBlock
            {
                Text = Steps[i].Label,
                FontSize = 15,
                Foreground = new SolidColorBrush(Color.FromArgb(0x66, 0xFF, 0xFF, 0xFF)),
                VerticalAlignment = VerticalAlignment.Center,
                Width = 300,
            };
            var check = new TextBlock
            {
                Text = "",
                FontSize = 15,
                Foreground = new SolidColorBrush(Color.FromRgb(0x2D, 0xD4, 0xBF)),
                VerticalAlignment = VerticalAlignment.Center,
            };
            rows[i] = label;
            checks[i] = check;
            row.Children.Add(label);
            row.Children.Add(check);
            stack.Children.Add(row);
        }

        card.Child = stack;

        int current = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        timer.Tick += (_, _) =>
        {
            if (current < Steps.Length)
            {
                rows[current].Foreground = Brushes.White;
                checks[current].Text = "✓";
                current++;
            }
            else
            {
                timer.Stop();
                onNext();
            }
        };
        timer.Start();

        return card;
    }
}
