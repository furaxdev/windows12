using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FuraxSettings.Pages;

/// <summary>Page "À propos" — rappelle explicitement que cette app N'EST PAS le vrai
/// Windows Settings, pour éviter toute confusion chez l'utilisateur.</summary>
internal static class AboutPage
{
    public static UIElement Build()
    {
        var stack = new StackPanel();
        stack.Children.Add(SettingsChrome.SectionTitle("À propos"));

        var card = SettingsChrome.Card(width: 760);
        var inner = new StackPanel();
        inner.Children.Add(new TextBlock
        {
            Text = "Furax Settings",
            FontSize = 20,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 0, 0, 8),
        });
        inner.Children.Add(new TextBlock
        {
            Text = "Panneau de réglages maison pour Windows 12 Beta (By FuraxDev). " +
                   "Regroupe uniquement nos propres personnalisations (thème, apps Furax).\n\n" +
                   "Ceci N'EST PAS le vrai panneau Windows Settings — pour le réseau, les comptes, " +
                   "les mises à jour, la sécurité, etc., utilise Win+I comme d'habitude : il reste " +
                   "entièrement intact et fonctionnel, cette app ne le remplace ni ne l'intercepte.",
            FontSize = 14,
            Foreground = new SolidColorBrush(Color.FromArgb(0xDD, 0xFF, 0xFF, 0xFF)),
            TextWrapping = TextWrapping.Wrap,
        });
        card.Child = inner;
        stack.Children.Add(card);
        return stack;
    }
}
