using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 04:18 : connexion au compte Microsoft (icônes Edge/OneDrive/Store/
/// Xbox/Teams/Office). ⚠️ 100% VISUEL — AUCUNE vraie authentification Microsoft n'a lieu
/// ici (ça nécessiterait d'implémenter le vrai protocole OAuth/MSA, hors de portée d'une
/// simple fenêtre). Le compte réellement utilisé reste le compte local créé par
/// autounattend.xml. Ne JAMAIS faire croire à une vraie connexion.</summary>
internal static class Account
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("COMPTE"));
        stack.Children.Add(OobeChrome.Title("Ajouter votre compte"));
        stack.Children.Add(OobeChrome.Body(
            "Connectez-vous pour synchroniser vos paramètres entre vos appareils."));

        var iconsRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
        foreach (var emoji in new[] { "🌐", "☁️", "🛒", "🎮", "👥", "📄" })
        {
            iconsRow.Children.Add(new TextBlock { Text = emoji, FontSize = 22, Margin = new Thickness(0, 0, 14, 0) });
        }
        stack.Children.Add(iconsRow);

        stack.Children.Add(new TextBlock
        {
            Text = "Adresse e-mail ou numéro de téléphone",
            Foreground = Brushes.White,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 6),
        });
        stack.Children.Add(OobeChrome.TextField());

        var skip = new TextBlock
        {
            Text = "Options de connexion hors ligne",
            Foreground = new SolidColorBrush(Color.FromArgb(0xBB, 0xFF, 0xFF, 0xFF)),
            TextDecorations = TextDecorations.Underline,
            Cursor = System.Windows.Input.Cursors.Hand,
            Margin = new Thickness(0, -8, 0, 24),
        };
        skip.MouseLeftButtonUp += (_, _) => onNext();
        stack.Children.Add(skip);

        var next = OobeChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
