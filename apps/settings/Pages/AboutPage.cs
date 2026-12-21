using System.Windows;
using System.Windows.Controls;

namespace FuraxSettings.Pages;

/// <summary>Page « About Furax » — rappelle explicitement que cette app N'EST PAS le vrai
/// Windows Settings, pour éviter toute confusion chez l'utilisateur.</summary>
internal static class AboutPage
{
    public static UIElement Build()
    {
        var stack = new StackPanel { MaxWidth = 780 };
        stack.Children.Add(Chrome.PageTitle("About Furax"));

        var card = Chrome.Card(padding: 22, marginBottom: 14);
        var inner = new StackPanel();
        inner.Children.Add(new TextBlock
        {
            Text = "Furax Settings",
            FontSize = 20,
            FontWeight = FontWeights.SemiBold,
            Foreground = Theme.Text,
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
            Foreground = Theme.TextMuted,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 21,
        });
        card.Child = inner;
        stack.Children.Add(card);

        stack.Children.Add(Chrome.Row("E946", "Windows 12 Beta", "Concept fan-made — aucune affiliation Microsoft"));
        stack.Children.Add(Chrome.Row("E713", "Build", "Windows 12 Beta — Furax Settings 2.0"));

        return stack;
    }
}
