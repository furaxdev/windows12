using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SetupWizard.Screens;

/// <summary>Vidéo 00:42 : écran de licence classique (case à cocher + texte légal).
/// Texte affiché = notre propre EULA.md (projet), jamais le texte légal Microsoft réel —
/// la vraie licence Windows est acceptée séparément dans le vrai Setup qui suit.</summary>
internal static class License
{
    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Contrat de licence"));

        var scroll = new ScrollViewer
        {
            Height = 220,
            Margin = new Thickness(0, 0, 0, 16),
            Content = new TextBlock
            {
                Text = "Ce build est une personnalisation non officielle (\"Windows 12 Beta\", " +
                       "projet FuraxDev), distribuée sous licence PolyForm Noncommercial. Il ne " +
                       "contient aucun fichier Microsoft : vous devez fournir votre propre ISO " +
                       "Windows 11 sous licence valide. La licence Windows elle-même reste à " +
                       "accepter séparément dans l'étape suivante (le vrai Windows Setup). " +
                       "Voir EULA.md et LICENSE à la racine du dépôt pour le texte complet.",
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(Color.FromArgb(0xDD, 0xFF, 0xFF, 0xFF)),
                FontSize = 13,
            },
        };
        stack.Children.Add(scroll);

        var check = new CheckBox
        {
            Content = "J'accepte les termes du contrat de licence",
            Foreground = Brushes.White,
            FontSize = 14,
            Margin = new Thickness(0, 0, 0, 20),
        };
        stack.Children.Add(check);

        var next = SetupChrome.PillButton("Suivant", enabled: false);
        check.Checked += (_, _) => next.IsEnabled = true;
        check.Unchecked += (_, _) => next.IsEnabled = false;
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
