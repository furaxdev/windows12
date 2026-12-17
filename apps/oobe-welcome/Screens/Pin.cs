using System;
using System.Windows;
using System.Windows.Controls;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 04:27 : configuration du PIN (Windows Hello). ⚠️ 100% VISUEL — AUCUN
/// vrai fournisseur d'identification (credential provider) n'est implémenté ici ; le PIN
/// saisi n'est stocké nulle part et ne protège rien de réel.</summary>
internal static class Pin
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card(560);
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("SÉCURITÉ"));
        stack.Children.Add(OobeChrome.Title("Créer un code PIN"));
        stack.Children.Add(OobeChrome.Body(
            "Pour plus de sécurité, ce compte nécessite un code PIN au lieu d'un mot de passe."));

        var pin1 = new PasswordBox
        {
            FontSize = 20,
            Padding = new Thickness(10),
            Margin = new Thickness(0, 0, 0, 12),
            MaxLength = 6,
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)),
            Foreground = System.Windows.Media.Brushes.White,
        };
        var pin2 = new PasswordBox
        {
            FontSize = 20,
            Padding = new Thickness(10),
            Margin = new Thickness(0, 0, 0, 24),
            MaxLength = 6,
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)),
            Foreground = System.Windows.Media.Brushes.White,
        };
        stack.Children.Add(new TextBlock { Text = "Code PIN", Foreground = System.Windows.Media.Brushes.White, FontSize = 13, Margin = new Thickness(0, 0, 0, 6) });
        stack.Children.Add(pin1);
        stack.Children.Add(new TextBlock { Text = "Confirmer le PIN", Foreground = System.Windows.Media.Brushes.White, FontSize = 13, Margin = new Thickness(0, 0, 0, 6) });
        stack.Children.Add(pin2);

        var next = OobeChrome.PillButton("OK");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
