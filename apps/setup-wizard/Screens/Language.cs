using System;
using System.Windows;
using System.Windows.Controls;

namespace SetupWizard.Screens;

/// <summary>Vidéo 00:09 : "Windows 12.1", 3 listes déroulantes (langue, format, clavier).
/// Purement cosmétique : les choix ne sont ni lus ni appliqués, le vrai Setup qui suit
/// redemandera réellement cette information.</summary>
internal static class Language
{
    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Windows 12"));
        stack.Children.Add(SetupChrome.Body("Sélectionnez la langue, le format et le clavier à installer."));

        stack.Children.Add(LabeledCombo("Langue à installer", new[] { "Français (France)", "English (United States)", "Deutsch (Deutschland)" }));
        stack.Children.Add(LabeledCombo("Format d'heure et de devise", new[] { "Français (France)", "English (United States)" }));
        stack.Children.Add(LabeledCombo("Méthode d'entrée (clavier)", new[] { "Français", "Français (Suisse)", "QWERTY US" }));

        var next = SetupChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }

    private static StackPanel LabeledCombo(string label, string[] options)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };
        panel.Children.Add(new TextBlock
        {
            Text = label,
            FontSize = 13,
            Foreground = System.Windows.Media.Brushes.White,
            Margin = new Thickness(0, 0, 0, 6),
        });
        var combo = new ComboBox
        {
            ItemsSource = options,
            SelectedIndex = 0,
            FontSize = 15,
            Padding = new Thickness(8),
            BorderThickness = new Thickness(0, 0, 0, 2),
            BorderBrush = new System.Windows.Media.LinearGradientBrush(
                System.Windows.Media.Color.FromRgb(0xF4, 0x72, 0xB6),
                System.Windows.Media.Color.FromRgb(0x3B, 0x4E, 0xE0), 0),
            Background = System.Windows.Media.Brushes.Transparent,
        };
        panel.Children.Add(combo);
        return panel;
    }
}
