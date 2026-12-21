using System.Windows;
using System.Windows.Controls;

namespace FuraxSettings.Pages;

/// <summary>Page « About Furax » — rappelle que cette app n'est pas le vrai Windows Settings.</summary>
internal static class AboutPage
{
    public static void Build(Canvas c)
    {
        Chrome.Title(c, "About Furax");

        var card = new Border
        {
            Width = 824,
            Height = 280,
            CornerRadius = new CornerRadius(16),
            Background = Theme.Card,
            BorderBrush = Theme.CardBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(28),
        };
        Canvas.SetLeft(card, 333);
        Canvas.SetTop(card, 401);

        var stack = new StackPanel();
        stack.Children.Add(Chrome.Text("Furax Settings", 0, 0, 24, Theme.Text, FontWeights.SemiBold));
        var body = Chrome.Text(
            "Panneau de réglages maison pour Windows 12 Beta (By FuraxDev).\n\n" +
            "Ceci N'EST PAS le vrai panneau Windows Settings — pour le réseau, les comptes, " +
            "les mises à jour, la sécurité, etc., utilise Win+I comme d'habitude : il reste " +
            "entièrement intègre et fonctionnel, cette app ne le remplace ni ne l'intercepte.",
            0, 42, 16, Theme.TextMuted);
        body.TextWrapping = TextWrapping.Wrap;
        body.Width = 760;
        stack.Children.Add(body);
        card.Child = stack;
        c.Children.Add(card);
    }
}
